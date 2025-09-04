using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.API.UIBuilders
{
    public class UIHelpers
    {
        private readonly CacheService _cacheService;
        public UIHelpers(CacheService cacheService)
        {
            _cacheService = cacheService;
        }
        public static string EncryptionKey = "9c0ef28fdeee4c2589afced8de8f0027";

        public struct ErrorCodes
        {
            public const string INVALID_USER = "INVALID_USER";

            public const string UNAUTHENTICATED_USER = "UNAUTHENTICATED_USER";
        }

        public struct FunctionalityCodes
        {
            public const string READING_USER_NAME_FROM_HEADER = "READING_USER_NAME_FROM_HEADER";
            public const string EXECUTING_ORDER = "EXECUTING_ORDER";

        }

        public int CreateExceptionLog(Exception ex, string functionaityCode, int operatingUserAccountId)
        {
            if (operatingUserAccountId == -1)
            {
                //Get the system admin user account

                if (_cacheService.GetCachedValue<int>(CacheServiceHelper.CachedConstants.SYS_ADMIN_USER_ACCOUNT_ID) == 0)
                {
                    //Not found

                    using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
                    {
                        UserAccount systemAdmin = userAccountBusinessLogic.GetByUserName(CacheServiceHelper.CachedConstants.SYS_ADMIN_USER_NAME);

                        if (systemAdmin != null)
                        {
                            _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.SYS_ADMIN_USER_ACCOUNT_ID,
                                systemAdmin.UserAccountID, new TimeSpan(365, 0, 0, 0));
                        }
                    }
                }
            }

            using (ExceptionLogBusinessLogic exceptionLogBusinessLogic = new ExceptionLogBusinessLogic())
            {
                ExceptionLog exceptionLog = new ExceptionLog();
                exceptionLog.ExceptionMessage = ex.Message;
                exceptionLog.StackTrace = ex.StackTrace;
                if (ex.InnerException != null)
                {
                    exceptionLog.ExceptionMessage += " ------- " + ex.InnerException.Message;
                    exceptionLog.StackTrace += " ------- ";
                    exceptionLog.StackTrace += ex.InnerException.StackTrace;
                }
                exceptionLog.FunctionalityCode = functionaityCode;
                int systemAdminUserAccountId = _cacheService.GetCachedValue<int>(CacheServiceHelper.CachedConstants.SYS_ADMIN_USER_ACCOUNT_ID);
                exceptionLog.OperatingUserAccountID = operatingUserAccountId == -1 ? systemAdminUserAccountId : operatingUserAccountId;
                exceptionLogBusinessLogic.Save(exceptionLog, systemAdminUserAccountId);
                return exceptionLog.ExceptionLogID;

            }
        }
    }
}
