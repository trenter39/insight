using System.Configuration;

namespace Insight.Services
{
    public abstract class BaseRepository
    {
        protected readonly string ConnectionString;

        protected BaseRepository()
        {
            ConnectionString =
                ConfigurationManager
                    .ConnectionStrings["DefaultConnection"]
                    .ConnectionString;
        }
    }
}
