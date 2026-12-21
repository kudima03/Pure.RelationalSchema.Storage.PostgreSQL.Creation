using System.Diagnostics;
using System.Reflection;
using System.Text;
using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests;

using Schema = Schema.Schema;

public sealed record PostgreSqlCreatedSchemaObjectMethodsTests
{
    [Fact]
    public void ThrowsOnToStringWithoutCreatingSchema()
    {
        RecordingConnection connection = new RecordingConnection();

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlCreatedSchema(Schema(), connection).ToString()
        );
        Assert.Empty(connection.Commands);
    }

    [Fact]
    public void ThrowsOnGetHashCodeWithoutCreatingSchema()
    {
        RecordingConnection connection = new RecordingConnection();

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlCreatedSchema(Schema(), connection).GetHashCode()
        );
        Assert.Empty(connection.Commands);
    }

    [Fact]
    public void ThrowsOnEqualsWithoutCreatingSchema()
    {
        RecordingConnection connection = new RecordingConnection();
        ISchema schema = Schema();

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlCreatedSchema(schema, connection).Equals(
                new PostgreSqlCreatedSchema(schema, connection)
            )
        );
        Assert.Empty(connection.Commands);
    }

    [Fact]
    public void ThrowsOnEqualsWithItself()
    {
        PostgreSqlCreatedSchema created = new PostgreSqlCreatedSchema(
            Schema(),
            new RecordingConnection()
        );

        _ = Assert.Throws<NotSupportedException>(() => created.Equals(created));
    }

    [Fact]
    public void ThrowsOnEqualsWithNull()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlCreatedSchema(Schema(), new RecordingConnection()).Equals(null)
        );
    }

    [Fact]
    public void ThrowsOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlCreatedSchema(Schema(), new RecordingConnection()).Equals(
                new object()
            )
        );
    }

    [Fact]
    public void ThrowsOnPrintMembersWithoutCreatingSchema()
    {
        RecordingConnection connection = new RecordingConnection();
        MethodInfo printMembers = typeof(PostgreSqlCreatedSchema).GetMethod(
            "PrintMembers",
            BindingFlags.Instance | BindingFlags.NonPublic
        )!;

        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () =>
                printMembers.Invoke(
                    new PostgreSqlCreatedSchema(Schema(), connection),
                    [new StringBuilder()]
                )
        );
        _ = Assert.IsType<NotSupportedException>(exception.InnerException);
        Assert.Empty(connection.Commands);
    }

    [Theory]
    [InlineData(nameof(PostgreSqlCreatedSchema.Name))]
    [InlineData(nameof(PostgreSqlCreatedSchema.Tables))]
    [InlineData(nameof(PostgreSqlCreatedSchema.ForeignKeys))]
    public void HidesPropertyFromDebugger(string property)
    {
        Assert.Equal(
            DebuggerBrowsableState.Never,
            typeof(PostgreSqlCreatedSchema)
                .GetProperty(property)!
                .GetCustomAttribute<DebuggerBrowsableAttribute>()!
                .State
        );
    }

    private static Schema Schema()
    {
        return new Schema(new RandomString(new UShort(20)), [], []);
    }
}
