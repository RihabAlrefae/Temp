//namespace EmployeeCoPilot.API.DatabaseEngine
//{
//    using EmployeeCoPilot.BusinessLogic.Cache;
//    using EmployeeCoPilot.API.Models;
//    using EmployeeCoPilot.API.UIBuilders;
//    using Oracle.ManagedDataAccess.Client;
//    using System.Data;


//    public class DBReader
//    {
//        private readonly CacheService _cacheService;
//        public DBReader(CacheService cacheService)
//        {
//            _cacheService = cacheService;
//        }
//        //string connectionString = "User Id=MOSTAFA_READ;Password=MOSTA$Sep24;Data Source=//10.100.209.40:1521/ERESREP.WORLD";
//        string connectionString = "User Id=DECISION_SYS;Password=Deci$Ion$Nov24;Data Source=//10.110.112.185:1521/ERESRACDR";

//        private OracleConnection _singletonConnection;
//        private OracleConnection SingletonConnection
//        {
//            get
//            {
//                if (_singletonConnection == null)
//                {
//                    _singletonConnection = new OracleConnection(connectionString);
//                    _singletonConnection.Open();
//                }
//                return _singletonConnection;
//            }
//        }
//        public string GetSingleData(string script, int operatingUserAccountId)
//        {
//            using (OracleConnection con = new OracleConnection(connectionString))
//            {
//                try
//                {
//                    con.Open();

//                    OracleCommand cmd = new OracleCommand(script, con);

//                    OracleDataReader reader = cmd.ExecuteReader();

//                    while (reader.Read())
//                    {
//                        return reader.GetString(0);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    new UIHelpers(_cacheService).CreateExceptionLog(ex, UIHelpers.FunctionalityCodes.EXECUTING_ORDER, operatingUserAccountId);
//                }
//                finally
//                {
//                    con.Close();
//                    Console.WriteLine("Connection closed");
//                }

//                return string.Empty;
//            }

//        }

//        public DataTable GetTabularData(string script,int operatingUserAccountId)
//        {
//            using (OracleConnection con = new OracleConnection(connectionString))
//            {
//                DataTable dataTable = new DataTable();

//                try
//                {
//                    con.Open();

//                    OracleCommand cmd = new OracleCommand(script, con);

//                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
//                    {
//                        // Create a DataTable to hold the query result
//                        dataTable = new DataTable();

//                        // Fill the DataTable with the result of the query
//                        adapter.Fill(dataTable);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    new UIHelpers(_cacheService).CreateExceptionLog(ex, UIHelpers.FunctionalityCodes.EXECUTING_ORDER, operatingUserAccountId);
//                }
//                finally
//                {
//                    con.Close();
//                    Console.WriteLine("Connection closed");
//                }

//                return dataTable;
//            }

//        }
//    }
//}
