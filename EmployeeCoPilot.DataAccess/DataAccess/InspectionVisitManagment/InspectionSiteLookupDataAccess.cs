using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;

namespace EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;

public class InspectionSiteLookupDataAccess : BaseDataAccess
{
    public InspectionSiteLookupDataAccess(AppDbContext context) : base(context)
    {
    }

    public List<InspectionSiteLookup> GetAll(int operatingUserAccountId)
    {
        return Context.InspectionSiteLookups.ToList();

    }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return Context.InspectionSiteLookups.FirstOrDefault(s => s.InspectionSiteLookupID == id);
    }
}
