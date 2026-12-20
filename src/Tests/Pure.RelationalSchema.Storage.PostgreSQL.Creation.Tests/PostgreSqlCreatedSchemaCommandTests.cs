using Pure.Primitives.Number;
using Pure.Primitives.Random.String;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests;

using Schema = Schema.Schema;

public sealed record PostgreSqlCreatedSchemaCommandTests
{
    [Fact]
    public void DisposesCommandAfterExecution()
    {
        RecordingConnection connection = new RecordingConnection();
        ISchema schema = new Schema(new RandomString(new UShort(20)), [], []);

        _ = new PostgreSqlCreatedSchema(schema, connection).Name;

        RecordingCommand command = connection.Commands.Single();
        Assert.NotEmpty(command.ExecutedText);
        Assert.False(command.DisposedWhileExecuting);
        Assert.True(command.Disposed);
    }

    [Fact]
    public void DoesNotCreateCommandBeforeRead()
    {
        RecordingConnection connection = new RecordingConnection();
        ISchema schema = new Schema(new RandomString(new UShort(20)), [], []);

        _ = new PostgreSqlCreatedSchema(schema, connection);

        Assert.Empty(connection.Commands);
    }

    [Fact]
    public void CreatesAndDisposesOneCommandForManyReads()
    {
        RecordingConnection connection = new RecordingConnection();
        ISchema schema = new Schema(new RandomString(new UShort(20)), [], []);
        ISchema created = new PostgreSqlCreatedSchema(schema, connection);

        _ = created.Name;
        _ = created.Tables;
        _ = created.ForeignKeys;

        Assert.True(connection.Commands.Single().Disposed);
    }
}
