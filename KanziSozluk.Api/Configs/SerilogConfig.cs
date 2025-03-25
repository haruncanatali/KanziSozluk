using KanziSozluk.Api.Configs.ColumnWriters;
using Serilog;
using Serilog.Sinks.PostgreSQL;

namespace KanziSozluk.Api.Configs
{
    public static class SerilogConfig
    {
        public static LoggerConfiguration CreateSerilogLogger(IConfiguration configuration)
        {
            var columnOptions = new Dictionary<string, ColumnWriterBase>
            {
                { "Message", new RenderedMessageColumnWriter() },
                { "MessageTemplate", new MessageTemplateColumnWriter() },
                { "Level", new LevelColumnWriter() },
                { "Timestamp", new TimestampColumnWriter() },
                { "Exception", new ExceptionColumnWriter() },
                { "LogEvent", new LogEventSerializedColumnWriter() },
                { "Username", new UsernameColumnWriter() },
                { "UserId", new UserIdColumnWriter() },
                { "StatusColor", new StatusColorColumnWriter() },
                { "RequestMethod", new RequestMethodColumnWriter() }
            };

            return new LoggerConfiguration()
                .WriteTo.PostgreSQL(
                    connectionString: configuration.GetConnectionString("PostgreSql"),
                    tableName: "Logs",
                    needAutoCreateTable: true,
                    columnOptions: columnOptions
                )
                .Enrich.FromLogContext()
                .MinimumLevel.Information();
        }
    }
}
