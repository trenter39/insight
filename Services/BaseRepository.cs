namespace Insight.Services
{
    public abstract class BaseRepository
    {
        private const string ConnectionStringEnvironmentVariable = "INSIGHT_DB_CONNECTION_STRING";

        protected readonly string ConnectionString;

        protected BaseRepository()
        {
            var connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Set the {ConnectionStringEnvironmentVariable} environment variable before using the database.");
            }

            ConnectionString = connectionString;
        }
    }
}
