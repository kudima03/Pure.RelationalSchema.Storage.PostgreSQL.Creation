using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Fakes;

/// <summary>
/// A connection that hands out <see cref="RecordingCommand"/> and needs no database.
/// </summary>
internal sealed record RecordingConnection : IDbConnection
{
    private readonly List<RecordingCommand> _commands;

    public RecordingConnection()
    {
        _commands = [];
    }

    public IReadOnlyList<RecordingCommand> Commands => _commands;

    [AllowNull]
    public string ConnectionString { get; set; } = "";

    public int ConnectionTimeout => 0;

    public string Database => "";

    public ConnectionState State => ConnectionState.Open;

    public IDbTransaction BeginTransaction()
    {
        throw new NotSupportedException();
    }

    public IDbTransaction BeginTransaction(IsolationLevel il)
    {
        throw new NotSupportedException();
    }

    public void ChangeDatabase(string databaseName)
    {
        throw new NotSupportedException();
    }

    public void Close() { }

    public IDbCommand CreateCommand()
    {
        RecordingCommand command = new RecordingCommand();
        _commands.Add(command);
        return command;
    }

    public void Open() { }

    public void Dispose() { }
}
