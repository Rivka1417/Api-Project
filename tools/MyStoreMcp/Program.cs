// Read-only MCP server for a SQL Server database.
// Connection string comes from the CONNECTION_STRING environment variable.
using System.ComponentModel;
using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// stdout is the MCP channel, so all logs must go to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class DbTools
{
    private const int MaxRows = 200;

    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("CONNECTION_STRING")
        ?? throw new InvalidOperationException("CONNECTION_STRING environment variable is not set.");

    [McpServerTool(Name = "list_tables", ReadOnly = true)]
    [Description("Lists all user tables in the database (schema and name).")]
    public static Task<string> ListTables(CancellationToken ct) =>
        RunQuery(
            "SELECT TABLE_SCHEMA, TABLE_NAME FROM INFORMATION_SCHEMA.TABLES " +
            "WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_SCHEMA, TABLE_NAME",
            null, ct);

    [McpServerTool(Name = "describe_table", ReadOnly = true)]
    [Description("Describes a table: its columns (type, length, nullability, default), primary key and foreign keys.")]
    public static async Task<string> DescribeTable(
        [Description("Table name, e.g. 'users' or 'dbo.users'.")] string table,
        CancellationToken ct)
    {
        var parts = table.Split('.', 2);
        var schema = parts.Length == 2 ? parts[0] : "dbo";
        var name = parts.Length == 2 ? parts[1] : parts[0];
        var p = new Dictionary<string, object> { ["@schema"] = schema, ["@name"] = name };

        var columns = await RunQuery(
            "SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE, " +
            "IS_NULLABLE, COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS " +
            "WHERE TABLE_SCHEMA = @schema AND TABLE_NAME = @name ORDER BY ORDINAL_POSITION", p, ct);

        var primaryKey = await RunQuery(
            "SELECT kcu.COLUMN_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc " +
            "JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME " +
            "WHERE tc.TABLE_SCHEMA = @schema AND tc.TABLE_NAME = @name AND tc.CONSTRAINT_TYPE = 'PRIMARY KEY'", p, ct);

        var foreignKeys = await RunQuery(
            "SELECT fk.name AS FK_NAME, COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS COLUMN_NAME, " +
            "OBJECT_SCHEMA_NAME(fkc.referenced_object_id) + '.' + OBJECT_NAME(fkc.referenced_object_id) AS REFERENCED_TABLE, " +
            "COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS REFERENCED_COLUMN " +
            "FROM sys.foreign_keys fk JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id " +
            "WHERE fk.parent_object_id = OBJECT_ID(QUOTENAME(@schema) + '.' + QUOTENAME(@name))", p, ct);

        return $"Columns:\n{columns}\n\nPrimary key:\n{primaryKey}\n\nForeign keys:\n{foreignKeys}";
    }

    [McpServerTool(Name = "read_data", ReadOnly = true)]
    [Description("Runs a single read-only SELECT query (may start with WITH) and returns up to 200 rows as JSON. " +
                 "Any statement that modifies data or schema is rejected.")]
    public static Task<string> ReadData(
        [Description("A T-SQL SELECT query.")] string sql,
        CancellationToken ct)
    {
        ValidateReadOnly(sql);
        return RunQuery(sql, null, ct);
    }

    // First safety layer: only a single plain SELECT is accepted.
    // Second layer: every query runs inside a transaction that is always rolled back.
    private static readonly Regex Forbidden = new(
        @"\b(INSERT|UPDATE|DELETE|MERGE|DROP|ALTER|CREATE|TRUNCATE|EXEC|EXECUTE|GRANT|REVOKE|DENY|BACKUP|RESTORE|INTO|OPENROWSET|OPENQUERY|OPENDATASOURCE|SHUTDOWN|KILL|DBCC|BULK|WAITFOR|SP_\w+|XP_\w+)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static void ValidateReadOnly(string sql)
    {
        // Remove comments and string literals before looking for keywords.
        var cleaned = Regex.Replace(sql, @"--[^\n]*|/\*.*?\*/", " ", RegexOptions.Singleline);
        cleaned = Regex.Replace(cleaned, @"'([^']|'')*'", "''");
        var trimmed = cleaned.Trim().TrimEnd(';').Trim();

        if (!Regex.IsMatch(trimmed, @"^(SELECT|WITH)\b", RegexOptions.IgnoreCase))
            throw new McpException("Only SELECT queries are allowed.");
        if (trimmed.Contains(';'))
            throw new McpException("Only a single statement is allowed.");
        var m = Forbidden.Match(trimmed);
        if (m.Success)
            throw new McpException($"Keyword '{m.Value}' is not allowed in a read-only query.");
    }

    private static async Task<string> RunQuery(string sql, Dictionary<string, object>? parameters, CancellationToken ct)
    {
        await using var conn = new SqlConnection(ConnectionString);
        await conn.OpenAsync(ct);
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        try
        {
            await using var cmd = new SqlCommand(sql, conn, tx) { CommandTimeout = 30 };
            if (parameters != null)
                foreach (var (k, v) in parameters)
                    cmd.Parameters.AddWithValue(k, v);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            var rows = new List<Dictionary<string, object?>>();
            var truncated = false;
            while (await reader.ReadAsync(ct))
            {
                if (rows.Count == MaxRows) { truncated = true; break; }
                var row = new Dictionary<string, object?>();
                for (var i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                rows.Add(row);
            }

            var json = JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true });
            return truncated ? $"{json}\n(truncated to the first {MaxRows} rows)" : json;
        }
        finally
        {
            await tx.RollbackAsync(CancellationToken.None);
        }
    }
}
