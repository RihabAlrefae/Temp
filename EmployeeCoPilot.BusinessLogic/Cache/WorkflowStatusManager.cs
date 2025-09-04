using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.Cache
{
    public class WorkflowStatusManager
    {
        private readonly CacheService _cacheService;
        public WorkflowStatusManager(CacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public List<BaseEntity> GetAllByCode(string code)
        {
            switch (code)
            {
                case CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCE_STEPS_STATUSES:
                    return this.GetCachedStatuses(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCE_STEPS_STATUSES);
                case CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCES_STATUSES:
                    return this.GetCachedStatuses(CacheServiceHelper.CachedConstants.WORKFLOW_INSTANCES_STATUSES);
                default:
                    return new List<BaseEntity>();

            }
        }

        private List<BaseEntity> GetCachedStatuses(string keyCode)
        {
            if (_cacheService.GetCachedValue<List<LookupContainer>>(keyCode) == null)
            {
                //Not found
                //TODO use the businesslogic based on the code using the factory

                BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();
                using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(keyCode, null, null) as BaseBusinessLogic)
                {
                    List<BaseEntity> lookupContainers = businessEntityFactory.GetAll(-1);

                    if (lookupContainers != null)
                    {
                        _cacheService.SetCachedValue(keyCode,
                            lookupContainers, new TimeSpan(365, 0, 0, 0));
                    }
                }
            }

            return _cacheService.GetCachedValue<List<BaseEntity>>(keyCode);
        }
    }
}
