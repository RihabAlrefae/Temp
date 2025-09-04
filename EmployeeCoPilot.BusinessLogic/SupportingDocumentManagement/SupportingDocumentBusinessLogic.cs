using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;

public class SupportingDocumentBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    public SupportingDocumentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public SupportingDocumentBusinessLogic() : base()
    {

    }

    public SupportingDocumentBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }



    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return base.Get(id, operatingUserAccountId);
    }

    public List<BaseEntity> GetAllByWorkflowDefinitionBusinessTypeID(int workflowDefinitionBusinessTypeID, int operatingUserAccountId)
    {
        SupportingDocumentDataAccess entityDataAccess = new SupportingDocumentDataAccess(Context);

        return entityDataAccess.GetAllByWorkflowDefinitionBusinessTypeID(workflowDefinitionBusinessTypeID, operatingUserAccountId);
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new SupportingDocument();
    }
}
