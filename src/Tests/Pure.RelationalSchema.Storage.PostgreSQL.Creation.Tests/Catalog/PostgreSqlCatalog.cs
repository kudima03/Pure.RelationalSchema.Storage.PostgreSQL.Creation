using System.Data;
using Pure.Primitives.String.Operations;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Catalog;

/// <summary>
/// Reads what PostgreSQL really created for a schema from its catalog, so tests do not
/// rely on the model they passed in.
/// </summary>
internal sealed record PostgreSqlCatalog
{
    private readonly IDbConnection _connection;

    public PostgreSqlCatalog(IDbConnection connection)
    {
        _connection = connection;
    }

    public static string PhysicalName(ISchema schema)
    {
        return new HexString(new SchemaHash(schema)).TextValue[..63];
    }

    public static string PhysicalName(ITable table)
    {
        return new HexString(new TableHash(table)).TextValue[..63];
    }

    public static string PhysicalName(IColumn column)
    {
        return new HexString(new ColumnHash(column)).TextValue[..63];
    }

    public static string ColumnLine(IColumn column, string dataType)
    {
        return $"{PhysicalName(column)} {dataType} NO";
    }

    public static string IndexLine(IIndex index)
    {
        return (index.IsUnique.BoolValue ? "unique" : "non-unique")
            + ":"
            + string.Join(",", index.Columns.Select(PhysicalName));
    }

    public static string ForeignKeyLine(IForeignKey foreignKey)
    {
        return PhysicalName(foreignKey.ReferencingTable)
            + "->"
            + PhysicalName(foreignKey.ReferencedTable)
            + ":"
            + string.Join(
                ",",
                foreignKey.ReferencingColumns.Zip(
                    foreignKey.ReferencedColumns,
                    (referencing, referenced) =>
                        $"{PhysicalName(referencing)}>{PhysicalName(referenced)}"
                )
            );
    }

    public bool SchemaExists(ISchema schema)
    {
        return Rows(
                $"""
                SELECT schema_name
                FROM information_schema.schemata
                WHERE schema_name = '{PhysicalName(schema)}'
                """
            ).Count == 1;
    }

    /// <summary>
    /// The physical names of the schema's tables, sorted.
    /// </summary>
    public IReadOnlyList<string> Tables(ISchema schema)
    {
        return SortedRows(
            $"""
            SELECT table_name
            FROM information_schema.tables
            WHERE table_schema = '{PhysicalName(schema)}'
            """
        );
    }

    /// <summary>
    /// One "name type nullable" line per column of the table, in column order.
    /// </summary>
    public IReadOnlyList<string> Columns(ISchema schema, ITable table)
    {
        return Rows(
            $"""
            SELECT column_name || ' ' || data_type || ' ' || is_nullable
            FROM information_schema.columns
            WHERE table_schema = '{PhysicalName(schema)}'
                AND table_name = '{PhysicalName(table)}'
            ORDER BY ordinal_position
            """
        );
    }

    /// <summary>
    /// One "unique:column,column" line per index of the table, columns in index order,
    /// lines sorted.
    /// </summary>
    public IReadOnlyList<string> Indexes(ISchema schema, ITable table)
    {
        return SortedRows(
            $"""
            SELECT CASE WHEN ix.indisunique THEN 'unique' ELSE 'non-unique' END
                || ':' || string_agg(a.attname, ',' ORDER BY k.ord)
            FROM pg_index ix
            JOIN pg_class t ON t.oid = ix.indrelid
            JOIN pg_namespace n ON n.oid = t.relnamespace
            CROSS JOIN LATERAL unnest(ix.indkey) WITH ORDINALITY AS k(attnum, ord)
            JOIN pg_attribute a ON a.attrelid = t.oid AND a.attnum = k.attnum
            WHERE n.nspname = '{PhysicalName(schema)}'
                AND t.relname = '{PhysicalName(table)}'
            GROUP BY ix.indexrelid, ix.indisunique
            """
        );
    }

    /// <summary>
    /// One "referencing->referenced:column>column,column>column" line per foreign key
    /// of the schema, column pairs in key order, lines sorted.
    /// </summary>
    public IReadOnlyList<string> ForeignKeys(ISchema schema)
    {
        return SortedRows(
            $"""
            SELECT rt.relname || '->' || ft.relname || ':'
                || string_agg(ra.attname || '>' || fa.attname, ',' ORDER BY k.ord)
            FROM pg_constraint c
            JOIN pg_namespace n ON n.oid = c.connamespace
            JOIN pg_class rt ON rt.oid = c.conrelid
            JOIN pg_class ft ON ft.oid = c.confrelid
            CROSS JOIN LATERAL unnest(c.conkey, c.confkey)
                WITH ORDINALITY AS k(referencing, referenced, ord)
            JOIN pg_attribute ra
                ON ra.attrelid = c.conrelid AND ra.attnum = k.referencing
            JOIN pg_attribute fa
                ON fa.attrelid = c.confrelid AND fa.attnum = k.referenced
            WHERE c.contype = 'f' AND n.nspname = '{PhysicalName(schema)}'
            GROUP BY c.oid, rt.relname, ft.relname
            """
        );
    }

    private IReadOnlyList<string> SortedRows(string query)
    {
        return [.. Rows(query).Order(StringComparer.Ordinal)];
    }

    private List<string> Rows(string query)
    {
        using IDbCommand command = _connection.CreateCommand();
        command.CommandText = query;
        using IDataReader reader = command.ExecuteReader();
        List<string> rows = [];
        while (reader.Read())
        {
            rows.Add(reader.GetString(0));
        }
        return rows;
    }
}
