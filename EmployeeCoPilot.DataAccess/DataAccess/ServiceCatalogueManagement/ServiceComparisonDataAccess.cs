using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;

namespace EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement
{
    public class ServiceComparisonDataAccess : BaseDataAccess
    {
        public ServiceComparisonDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ServiceComparison.FirstOrDefault(x => x.ServiceComparisonID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.ServiceComparison.ToList<BaseEntity>();
        }   
        public List<BaseEntity> GetByInstanceId(int instanceId, int operatingUserAccountId)
        {
            return Context.ServiceComparison.Where(s => s.WorkflowInstanceID == instanceId).ToList<BaseEntity>();
        }   
        public BaseEntity GetByServiceId(int serviceId, int operatingUserAccountId)
        {
            return Context.ServiceComparison.FirstOrDefault(s => s.ServiceCatalogueItemID == serviceId);
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            var comparison = entity as ServiceComparison;
            if (comparison.IsNew)
            {
                Context.ServiceComparison.Add(comparison);
            }
            else
            {
                var existing = Context.ServiceComparison.FirstOrDefault(x => x.ServiceComparisonID == comparison.ServiceComparisonID);
                if (existing != null)
                {
                    Context.Entry(existing).CurrentValues.SetValues(comparison);
                }
            }
            Context.SaveChanges();
            return comparison;
        }
    }

}
