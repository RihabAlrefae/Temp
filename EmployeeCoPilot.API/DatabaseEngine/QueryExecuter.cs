using EmployeeCoPilot.API.DatabaseEngine.Reader;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.BusinessLogic.Cache;
using System.Data;

namespace EmployeeCoPilot.API.DatabaseEngine
{
    public class QueryExecuter
    {
        private readonly CacheService _cacheService;
        public QueryExecuter(CacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public DataTable ExecuteQuery(string queryStatement, QueryTargetServer queryTargetServer, int operatingUserAccountId)
        {
            var _dbReaderFactory = new DbReaderFactory(_cacheService);

            IDbReader dBReader = _dbReaderFactory.Create(queryTargetServer);

            //DBReader dBReader = new DBReader(_cacheService);

            queryStatement = queryStatement.ToUpper();

            DataTable dataTable = dBReader.GetTabularData(queryStatement, operatingUserAccountId);

            return dataTable;
        }
    }
}
