using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Catalog;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests;

using Column = Column.Column;
using Index = Index.Index;
using Schema = Schema.Schema;
using Table = Table.Table;

public sealed record PostgreSqlCreatedSchemaIndexTests : IClassFixture<DatabaseFixture>
{
    private readonly PostgreSqlCatalog _catalog;

    private readonly DatabaseFixture _fixture;

    public PostgreSqlCreatedSchemaIndexTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _catalog = new PostgreSqlCatalog(fixture.Connection);
    }

    [Fact]
    public void CreatesIndexesThatReorderEachOther()
    {
        IColumn tenant = new Column(
            new RandomString(new UShort(20)),
            new IntColumnType()
        );
        IColumn created = new Column(
            new RandomString(new UShort(20)),
            new DateTimeColumnType()
        );
        ITable table = new Table(
            new RandomString(new UShort(20)),
            [tenant, created],
            [
                new Index(new False(), [tenant, created]),
                new Index(new False(), [created, tenant]),
            ]
        );
        ISchema schema = new Schema(new RandomString(new UShort(20)), [table], []);

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.Equal(
            new[]
            {
                $"non-unique:{PostgreSqlCatalog.PhysicalName(tenant)},{PostgreSqlCatalog.PhysicalName(created)}",
                $"non-unique:{PostgreSqlCatalog.PhysicalName(created)},{PostgreSqlCatalog.PhysicalName(tenant)}",
            }.Order(StringComparer.Ordinal),
            _catalog.Indexes(schema, table)
        );
    }

    [Fact]
    public void CreatesIndexesForEveryOrderOfThreeColumns()
    {
        IReadOnlyList<IColumn> columns =
        [
            new Column(new RandomString(new UShort(20)), new IntColumnType()),
            new Column(new RandomString(new UShort(20)), new StringColumnType()),
            new Column(new RandomString(new UShort(20)), new LongColumnType()),
        ];
        int[][] orders =
        [
            [0, 1, 2],
            [0, 2, 1],
            [1, 0, 2],
            [1, 2, 0],
            [2, 0, 1],
            [2, 1, 0],
        ];
        IReadOnlyList<IIndex> indexes =
        [
            .. orders.Select(order => new Index(
                new False(),
                order.Select(position => columns[position])
            )),
        ];
        ITable table = new Table(new RandomString(new UShort(20)), columns, indexes);
        ISchema schema = new Schema(new RandomString(new UShort(20)), [table], []);

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.Equal(
            orders
                .Select(order =>
                    "non-unique:"
                    + string.Join(
                        ",",
                        order.Select(position =>
                            PostgreSqlCatalog.PhysicalName(columns[position])
                        )
                    )
                )
                .Order(StringComparer.Ordinal),
            _catalog.Indexes(schema, table)
        );
    }

    [Fact]
    public void CreatesUniqueAndNonUniqueIndexesOnTheSameColumns()
    {
        IColumn column = new Column(
            new RandomString(new UShort(20)),
            new IntColumnType()
        );
        ITable table = new Table(
            new RandomString(new UShort(20)),
            [column],
            [new Index(new True(), [column]), new Index(new False(), [column])]
        );
        ISchema schema = new Schema(new RandomString(new UShort(20)), [table], []);

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.Equal(
            [
                $"non-unique:{PostgreSqlCatalog.PhysicalName(column)}",
                $"unique:{PostgreSqlCatalog.PhysicalName(column)}",
            ],
            _catalog.Indexes(schema, table)
        );
    }

    [Fact]
    public void CreatesOneIndexForTwoEqualIndexes()
    {
        IColumn first = new Column(new RandomString(new UShort(20)), new IntColumnType());
        IColumn second = new Column(
            new RandomString(new UShort(20)),
            new IntColumnType()
        );
        ITable table = new Table(
            new RandomString(new UShort(20)),
            [first, second],
            [
                new Index(new True(), [first, second]),
                new Index(new True(), [first, second]),
            ]
        );
        ISchema schema = new Schema(new RandomString(new UShort(20)), [table], []);

        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;

        Assert.Equal(
            [
                $"unique:{PostgreSqlCatalog.PhysicalName(first)},{PostgreSqlCatalog.PhysicalName(second)}",
            ],
            _catalog.Indexes(schema, table)
        );
    }
}
