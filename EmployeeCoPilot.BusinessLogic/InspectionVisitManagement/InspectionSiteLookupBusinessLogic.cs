using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;

public class InspectionSiteLookupBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    public InspectionSiteLookupBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    { }

    public InspectionSiteLookupBusinessLogic() : base() {}

    public InspectionSiteLookupBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }


    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        var inspectionSiteLookupDataAccess = new InspectionSiteLookupDataAccess(Context);
        return inspectionSiteLookupDataAccess.Get(id, operatingUserAccountId);
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        var inspectionSiteLookup = new InspectionSiteLookup();
        return inspectionSiteLookup;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }
    
}
