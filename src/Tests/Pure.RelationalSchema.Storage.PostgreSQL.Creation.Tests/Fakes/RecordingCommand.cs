using System.Data;
using System.Diagnostics.CodeAnalysis;
using Npgsql;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Creation.Tests.Fakes;

/// <summary>
/// A command that records its disposal and the text it was asked to execute, and
/// executes nothing.
/// </summary>
internal sealed record RecordingCommand : IDbCommand
{
    private readonly NpgsqlCommand _origin;

    public RecordingCommand()
    {
        _origin = new NpgsqlCommand();
    }

    public bool Disposed { get; private set; }

    public bool DisposedWhileExecuting { get; private set; }

    public string ExecutedText { get; private set; } = "";

    [AllowNull]
    public string CommandText
    {
        get => _origin.CommandText;
        set => _origin.CommandText = value;
    }

    public int CommandTimeout
    {
        get => _origin.CommandTimeout;
        set => _origin.CommandTimeout = value;
    }

    public CommandType CommandType
    {
        get => _origin.CommandType;
        set => _origin.CommandType = value;
    }

    public IDbConnection? Connection
    {
        get => _origin.Connection;
        set => _origin.Connection = (NpgsqlConnection?)value;
    }

    public IDataParameterCollection Parameters => _origin.Parameters;

    public IDbTransaction? Transaction
    {
        get => _origin.Transaction;
        set => _origin.Transaction = (NpgsqlTransaction?)value;
    }

    public UpdateRowSource UpdatedRowSource
    {
        get => _origin.UpdatedRowSource;
        set => _origin.UpdatedRowSource = value;
    }

    public void Cancel()
    {
        _origin.Cancel();
    }

    public IDbDataParameter CreateParameter()
    {
        return _origin.CreateParameter();
    }

    public int ExecuteNonQuery()
    {
        DisposedWhileExecuting = Disposed;
        ExecutedText = _origin.CommandText;
        return 0;
    }

    public IDataReader ExecuteReader()
    {
        throw new NotSupportedException();
    }

    public IDataReader ExecuteReader(CommandBehavior behavior)
    {
        throw new NotSupportedException();
    }

    public object? ExecuteScalar()
    {
        throw new NotSupportedException();
    }

    public void Prepare()
    {
        _origin.Prepare();
    }

    public void Dispose()
    {
        Disposed = true;
        _origin.Dispose();
    }
}
