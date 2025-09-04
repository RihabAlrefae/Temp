using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowInstanceStepStatusBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private readonly CacheService _cacheService;

    internal WorkflowInstanceStepStatusBusinessLogic(AppDbContext context,
        List<BusinessValidationResult> businessValidationResults,
        CacheService cacheService) :
        base(context, businessValidationResults) 
    {
        _cacheService = cacheService;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new WorkflowStepStatus();
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        if (_cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCE_STEPS_STATUSES) == null)
        {
            //Not found
            var workflowStepStatusDataAccess = new WorkflowStepStatusDataAccess(Context);

            List<BaseEntity> businessObjects = workflowStepStatusDataAccess.GetAll(operatingUserAccountId);

            if (businessObjects != null)
            {
                _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCE_STEPS_STATUSES,
                    businessObjects, new TimeSpan(365, 0, 0, 0));
            }
        }

        return _cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCE_STEPS_STATUSES);
    }

    public int GetStepStatusByCode(string stepStatusCode)
    {
        List<BaseEntity> list = this.GetAll(-1);

        foreach (BaseEntity baseEntity in list)
        {
            if (((WorkflowStepStatus)baseEntity).Code == stepStatusCode)
            {
                return baseEntity.GetIdentity();
            }
        }
        return 0;
    }

    public string GetStepStatusById(int stepStatusId)
    {
        List<BaseEntity> list = this.GetAll(-1);

        foreach (BaseEntity baseEntity in list)
        {
            var statusEntity = (WorkflowStepStatus)baseEntity;
            if (statusEntity.WorkflowStepStatusID == stepStatusId)
            {
                return statusEntity.Code;
            }
        }
        return "";
    }
}
