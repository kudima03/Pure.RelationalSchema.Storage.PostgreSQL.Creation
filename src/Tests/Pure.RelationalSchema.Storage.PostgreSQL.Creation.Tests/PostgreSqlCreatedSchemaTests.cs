using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Catalog;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests;

using Column = Column.Column;
using ForeignKey = ForeignKey.ForeignKey;
using Index = Index.Index;
using Schema = Schema.Schema;
using Table = Table.Table;

public sealed record PostgreSqlCreatedSchemaTests : IClassFixture<DatabaseFixture>
{
    private readonly PostgreSqlCatalog _catalog;

    private readonly DatabaseFixture _fixture;

    public PostgreSqlCreatedSchemaTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _catalog = new PostgreSqlCatalog(fixture.Connection);
    }

    [Fact]
    public void CreateSchema()
    {
        IReadOnlyList<IColumn> columns1 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new StringColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
        ];

        IReadOnlyList<IColumn> columns2 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new TimeColumnType()),
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
        ];

        ITable table1 = new Table(
            new String("Test"),
            columns1,
            [
                new Index(new True(), columns1.Take(1)),
                new Index(new True(), columns1.Skip(1).Take(1)),
                new Index(new False(), columns1.Skip(2).Take(2)),
            ]
        );

        ITable table2 = new Table(
            new String("Test"),
            columns2,
            [
                new Index(new True(), columns2.Take(1)),
                new Index(new True(), columns2.Skip(1).Take(1)),
                new Index(new False(), columns2.Skip(2).Take(2)),
            ]
        );

        IForeignKey foreignKey1 = new ForeignKey(
            table1,
            [table1.Columns.First()],
            table2,
            [table2.Columns.First()]
        );

        IForeignKey foreignKey2 = new ForeignKey(
            table1,
            [table1.Columns.Skip(1).First()],
            table2,
            [table2.Columns.Skip(1).First()]
        );

        ISchema schema = new Schema(
            new String("Test1"),
            [table1, table2],
            [foreignKey1, foreignKey2]
        );

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.True(_catalog.SchemaExists(schema));
        Assert.Equal(ExpectedTables(table1, table2), _catalog.Tables(schema));
        Assert.Equal(
            [
                PostgreSqlCatalog.ColumnLine(columns1[0], "date"),
                PostgreSqlCatalog.ColumnLine(columns1[1], "bigint"),
                PostgreSqlCatalog.ColumnLine(columns1[2], "text"),
                PostgreSqlCatalog.ColumnLine(columns1[3], "numeric"),
            ],
            _catalog.Columns(schema, table1)
        );
        Assert.Equal(
            [
                PostgreSqlCatalog.ColumnLine(columns2[0], "date"),
                PostgreSqlCatalog.ColumnLine(columns2[1], "bigint"),
                PostgreSqlCatalog.ColumnLine(columns2[2], "time without time zone"),
                PostgreSqlCatalog.ColumnLine(columns2[3], "integer"),
            ],
            _catalog.Columns(schema, table2)
        );
        Assert.Equal(3, _catalog.Indexes(schema, table1).Count);
        Assert.Equal(ExpectedIndexes(table1), _catalog.Indexes(schema, table1));
        Assert.Equal(ExpectedIndexes(table2), _catalog.Indexes(schema, table2));
        Assert.Equal(
            ExpectedForeignKeys(foreignKey1, foreignKey2),
            _catalog.ForeignKeys(schema)
        );
    }

    [Fact]
    public void CreateSchemaWithNoColumns()
    {
        ITable table1 = new Table(new RandomString(new UShort(20)), [], []);

        ITable table2 = new Table(new RandomString(new UShort(20)), [], []);

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table1, table2],
            []
        );

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.True(_catalog.SchemaExists(schema));
        Assert.Equal(ExpectedTables(table1, table2), _catalog.Tables(schema));
        Assert.Empty(_catalog.Columns(schema, table1));
        Assert.Empty(_catalog.Columns(schema, table2));
        Assert.Empty(_catalog.Indexes(schema, table1));
        Assert.Empty(_catalog.Indexes(schema, table2));
    }

    [Fact]
    public void CreateSchemaWithNoIndexes()
    {
        IReadOnlyList<IColumn> columns1 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new StringColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
        ];

        IReadOnlyList<IColumn> columns2 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new TimeColumnType()),
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
        ];

        ITable table1 = new Table(new RandomString(new UShort(20)), columns1, []);

        ITable table2 = new Table(new RandomString(new UShort(20)), columns2, []);

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table1, table2],
            []
        );

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.True(_catalog.SchemaExists(schema));
        Assert.Equal(ExpectedTables(table1, table2), _catalog.Tables(schema));
        Assert.Equal(4, _catalog.Columns(schema, table1).Count);
        Assert.Equal(4, _catalog.Columns(schema, table2).Count);
        Assert.Empty(_catalog.Indexes(schema, table1));
        Assert.Empty(_catalog.Indexes(schema, table2));
        Assert.Empty(_catalog.ForeignKeys(schema));
    }

    [Fact]
    public void CreateSchemaWithNoTables()
    {
        ISchema schema = new Schema(new RandomString(new UShort(20)), [], []);

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.True(_catalog.SchemaExists(schema));
        Assert.Empty(_catalog.Tables(schema));
        Assert.Empty(_catalog.ForeignKeys(schema));
    }

    [Fact]
    public void CreateSchemaWithNoForeignKeys()
    {
        IReadOnlyList<IColumn> columns1 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new StringColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
        ];

        IReadOnlyList<IColumn> columns2 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new TimeColumnType()),
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
        ];

        ITable table1 = new Table(
            new RandomString(new UShort(20)),
            columns1,
            [
                new Index(new True(), columns1.Take(1)),
                new Index(new True(), columns1.Skip(1).Take(1)),
                new Index(new False(), columns1.Skip(2).Take(2)),
            ]
        );

        ITable table2 = new Table(
            new RandomString(new UShort(20)),
            columns2,
            [
                new Index(new True(), columns2.Take(1)),
                new Index(new True(), columns2.Skip(1).Take(1)),
                new Index(new False(), columns2.Skip(2).Take(2)),
            ]
        );

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table1, table2],
            []
        );

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.True(_catalog.SchemaExists(schema));
        Assert.Equal(ExpectedTables(table1, table2), _catalog.Tables(schema));
        Assert.Equal(ExpectedIndexes(table1), _catalog.Indexes(schema, table1));
        Assert.Equal(ExpectedIndexes(table2), _catalog.Indexes(schema, table2));
        Assert.Empty(_catalog.ForeignKeys(schema));
    }

    [Fact]
    public void CreateSchemaWithCompositeForeignKeys()
    {
        IReadOnlyList<IColumn> columns1 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
        ];

        IReadOnlyList<IColumn> columns2 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
        ];

        ITable table1 = new Table(
            new RandomString(new UShort(20)),
            columns1,
            [
                new Index(new True(), columns1.Take(2)),
                new Index(new True(), columns1.TakeLast(2)),
            ]
        );

        ITable table2 = new Table(
            new RandomString(new UShort(20)),
            columns2,
            [
                new Index(new True(), columns2.Take(2)),
                new Index(new True(), columns2.TakeLast(2)),
            ]
        );

        IForeignKey foreignKey1 = new ForeignKey(
            table1,
            table1.Columns.Take(2),
            table2,
            table2.Columns.Take(2)
        );

        IForeignKey foreignKey2 = new ForeignKey(
            table1,
            table1.Columns.TakeLast(2),
            table2,
            table2.Columns.TakeLast(2)
        );

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table1, table2],
            [foreignKey1, foreignKey2]
        );

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.True(_catalog.SchemaExists(schema));
        Assert.Equal(ExpectedIndexes(table1), _catalog.Indexes(schema, table1));
        Assert.Equal(ExpectedIndexes(table2), _catalog.Indexes(schema, table2));
        Assert.Equal(
            ExpectedForeignKeys(foreignKey1, foreignKey2),
            _catalog.ForeignKeys(schema)
        );
    }

    [Fact]
    public void CreateSchemaOnExisting()
    {
        IReadOnlyList<IColumn> columns1 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new StringColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
        ];

        IReadOnlyList<IColumn> columns2 =
        [
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new TimeColumnType()),
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
        ];

        ITable table1 = new Table(
            new RandomString(new UShort(20)),
            columns1,
            [
                new Index(new True(), columns1.Take(1)),
                new Index(new True(), columns1.Skip(1).Take(1)),
                new Index(new False(), columns1.Skip(2).Take(2)),
            ]
        );

        ITable table2 = new Table(
            new RandomString(new UShort(20)),
            columns2,
            [
                new Index(new True(), columns2.Take(1)),
                new Index(new True(), columns2.Skip(1).Take(1)),
                new Index(new False(), columns2.Skip(2).Take(2)),
            ]
        );

        IForeignKey foreignKey1 = new ForeignKey(
            table1,
            [table1.Columns.First()],
            table2,
            [table2.Columns.First()]
        );

        IForeignKey foreignKey2 = new ForeignKey(
            table1,
            [table1.Columns.Skip(1).First()],
            table2,
            [table2.Columns.Skip(1).First()]
        );

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table1, table2],
            [foreignKey1, foreignKey2]
        );

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        IReadOnlyList<string> created = CatalogState(schema);

        _ = new PostgreSqlCreatedSchema(
            new PostgreSqlCreatedSchema(schema, _fixture.Connection),
            _fixture.Connection
        ).Name;

        Assert.Equal(created, CatalogState(schema));
        Assert.Equal(ExpectedTables(table1, table2), _catalog.Tables(schema));
        Assert.Equal(4, _catalog.Columns(schema, table1).Count);
        Assert.Equal(4, _catalog.Columns(schema, table2).Count);
        Assert.Equal(ExpectedIndexes(table1), _catalog.Indexes(schema, table1));
        Assert.Equal(ExpectedIndexes(table2), _catalog.Indexes(schema, table2));
        Assert.Equal(
            ExpectedForeignKeys(foreignKey1, foreignKey2),
            _catalog.ForeignKeys(schema)
        );
    }

    [Fact]
    public void CreatesColumnsOfEveryType()
    {
        IReadOnlyList<IColumn> columns =
        [
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
            new Column(new RandomString(new UShort(20)), new BoolColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
            new Column(new RandomString(new UShort(20)), new UShortColumnType()),
            new Column(new RandomString(new UShort(20)), new UIntColumnType()),
            new Column(new RandomString(new UShort(20)), new ULongColumnType()),
            new Column(new RandomString(new UShort(20)), new StringColumnType()),
            new Column(new RandomString(new UShort(20)), new DateColumnType()),
            new Column(new RandomString(new UShort(20)), new DateTimeColumnType()),
            new Column(new RandomString(new UShort(20)), new TimeColumnType()),
            new Column(new RandomString(new UShort(20)), new DeterminedHashColumnType()),
            new Column(new RandomString(new UShort(20)), new DoubleColumnType()),
            new Column(new RandomString(new UShort(20)), new FloatColumnType()),
            new Column(new RandomString(new UShort(20)), new UuidColumnType()),
        ];
        ITable table = new Table(new RandomString(new UShort(20)), columns, []);
        ISchema schema = new Schema(new RandomString(new UShort(20)), [table], []);

        IReadOnlyList<string> types =
        [
            "integer",
            "boolean",
            "bigint",
            "integer",
            "bigint",
            "numeric",
            "text",
            "date",
            "timestamp without time zone",
            "time without time zone",
            "bytea",
            "double precision",
            "real",
            "uuid",
        ];

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.Equal(
            types.Zip(columns, (type, column) =>
                PostgreSqlCatalog.ColumnLine(column, type)
            ),
            _catalog.Columns(schema, table)
        );
    }

    [Fact]
    public void ThrowsOnForeignKeyToTableOfAnotherSchema()
    {
        (ITable table, ITable otherSchemaTable) = TablePair();

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table],
            [
                new ForeignKey(
                    table,
                    table.Columns.Take(1),
                    otherSchemaTable,
                    otherSchemaTable.Columns.Take(1)
                ),
            ]
        );

        _ = Assert.Throws<ArgumentException>(() =>
            new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name
        );
        Assert.False(_catalog.SchemaExists(schema));
    }

    [Fact]
    public void ThrowsOnForeignKeyFromTableOfAnotherSchema()
    {
        (ITable table, ITable otherSchemaTable) = TablePair();

        ISchema schema = new Schema(
            new RandomString(new UShort(20)),
            [table],
            [
                new ForeignKey(
                    otherSchemaTable,
                    otherSchemaTable.Columns.Take(1),
                    table,
                    table.Columns.Take(1)
                ),
            ]
        );

        _ = Assert.Throws<ArgumentException>(() =>
            new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name
        );
        Assert.False(_catalog.SchemaExists(schema));
    }

    private static IEnumerable<string> ExpectedTables(params ITable[] tables)
    {
        return tables
            .Select(PostgreSqlCatalog.PhysicalName)
            .Order(StringComparer.Ordinal);
    }

    private static IEnumerable<string> ExpectedIndexes(ITable table)
    {
        return table
            .Indexes.Select(PostgreSqlCatalog.IndexLine)
            .Order(StringComparer.Ordinal);
    }

    private static IEnumerable<string> ExpectedForeignKeys(
        params IForeignKey[] foreignKeys
    )
    {
        return foreignKeys
            .Select(PostgreSqlCatalog.ForeignKeyLine)
            .Order(StringComparer.Ordinal);
    }

    private IReadOnlyList<string> CatalogState(ISchema schema)
    {
        return
        [
            .. _catalog.Tables(schema),
            .. schema.Tables.SelectMany(table =>
                _catalog.Columns(schema, table).Concat(_catalog.Indexes(schema, table))
            ),
            .. _catalog.ForeignKeys(schema),
        ];
    }

    private static (ITable, ITable) TablePair()
    {
        IReadOnlyList<IColumn> columns1 =
        [
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
        ];

        IReadOnlyList<IColumn> columns2 =
        [
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
        ];

        return (
            new Table(
                new RandomString(new UShort(20)),
                columns1,
                [new Index(new True(), columns1)]
            ),
            new Table(
                new RandomString(new UShort(20)),
                columns2,
                [new Index(new True(), columns2)]
            )
        );
    }
}
