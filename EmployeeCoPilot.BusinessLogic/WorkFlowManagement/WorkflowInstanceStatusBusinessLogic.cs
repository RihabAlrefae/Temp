using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowInstanceStatusBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private readonly CacheService _cacheService;

    internal WorkflowInstanceStatusBusinessLogic(AppDbContext context,
        List<BusinessValidationResult> businessValidationResults,
        CacheService cacheService = null) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new WorkflowStatus();
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        if (_cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCES_STATUSES) == null)
        {
            //Not found

            using (BusinessObjectBusinessLogic businessObjectBusinessLogic = new BusinessObjectBusinessLogic())
            {
                var workflowStatusDataAccess = new WorkflowStatusDataAccess(Context);

                List<BaseEntity> businessObjects = workflowStatusDataAccess.GetAll(operatingUserAccountId);

                if (businessObjects != null)
                {
                    _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCES_STATUSES,
                        businessObjects, new TimeSpan(365, 0, 0, 0));
                }
            }
        }

        return _cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCES_STATUSES);

    }
    public int GetInstanceStatusByCode(string workflowStatusCode)
    {
        List<BaseEntity> list = this.GetAll(-1);

        foreach (BaseEntity baseEntity in list)
        {
            if (((WorkflowStatus)baseEntity).Code == workflowStatusCode)
            {
                return baseEntity.GetIdentity();
            }
        }
        return 0;
    }

    public string GetInstanceStatusById(int workflowStatusId)
    {
        List<BaseEntity> list = this.GetAll(-1);

        foreach (BaseEntity baseEntity in list)
        {
            var statusEntity = (WorkflowStatus)baseEntity;
            if (statusEntity.WorkflowStatusID == workflowStatusId)
            {
                return statusEntity.Code;
            }
        }
        return "";
    }

}
