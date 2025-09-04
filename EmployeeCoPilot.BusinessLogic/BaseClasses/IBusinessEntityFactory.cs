using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.BaseClasses
{
    public interface IBusinessEntityFactory
    {
        BaseEntity CreateBusinessEntity();
    }
}
