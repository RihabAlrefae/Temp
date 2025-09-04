using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.BusinessLogic.Cache;

namespace EmployeeCoPilot.API.DatabaseEngine.Reader
{
    public class DbReaderFactory
    {
        private readonly CacheService _cacheService;

        public DbReaderFactory(CacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public IDbReader Create(QueryTargetServer type)
        {
            switch (type)
            {
                case QueryTargetServer.Oracle:
                    return new OracleDbReader(_cacheService);
                case QueryTargetServer.Sql:
                    return new SqlDbReader(_cacheService);
                default:
                    throw new ArgumentException("Invalid database type specified.");
            }
        }
    }
}
