using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

namespace EmployeeCoPilot.BusinessLogic.BusinessConfigurationManagement;

public class ReportsBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    public ReportsBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public ReportsBusinessLogic() : base()
    {

    }

    public ReportsBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new SupportingDocument();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        BaseEntityList randomeList = new BaseEntityList();

        randomeList.List = new List<BaseEntity>();

        return randomeList;
    }
}
