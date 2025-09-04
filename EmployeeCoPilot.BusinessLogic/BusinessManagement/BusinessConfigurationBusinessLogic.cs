using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.SupportingDocuments;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

namespace EmployeeCoPilot.BusinessLogic.BusinessConfigurationManagement;

public class BusinessConfigurationBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    public BusinessConfigurationBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public BusinessConfigurationBusinessLogic() : base()
    {

    }

    public BusinessConfigurationBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    public List<BusinessConfiguration> GetAll(int operatingUserAccountId = -1)
    {
        var BusinessConfigurationDataAccess = new BusinessConfigurationDataAccess(Context);
        return BusinessConfigurationDataAccess.GetAll(operatingUserAccountId);
    }
    public BaseEntity CreateBusinessEntity()
    {
        return new SupportingDocument();
    }
}
