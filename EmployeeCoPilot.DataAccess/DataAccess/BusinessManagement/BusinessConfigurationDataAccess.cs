using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessConfigurationDataAccess : BaseDataAccess
    {
        public BusinessConfigurationDataAccess(AppDbContext context) : base(context)
        {

        }

        public List<BusinessConfiguration> GetAll(int operatingUserAccountId)
        {
            return Context.BusinessConfigurations.ToList();

        }

    }
}
