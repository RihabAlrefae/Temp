using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.BusinessLogic.LookupManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.BusinessLogic.BusinessConfigurationManagement;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;
using EmployeeCoPilot.DataAccess.Models.Inspection;

namespace EmployeeCoPilot.BusinessLogic.Cache
{
    public class LookupManager
    {
        private readonly CacheService _cacheService;
        public LookupManager(CacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public List<LookupContainer> GetAllByLookupCode(string lookupCode)
        {
            switch (lookupCode)
            {
                case CacheServiceHelper.CachedConstants.SYSTEM_MODULES:
                case CacheServiceHelper.CachedConstants.TASKS_PRIORITY:
                case CacheServiceHelper.CachedConstants.TASKS_SOURCE:
                case CacheServiceHelper.CachedConstants.EXTERNAL_SOURCE:
                case CacheServiceHelper.CachedConstants.BUSINESS_REQUIREMENT_REASON:
                case CacheServiceHelper.CachedConstants.BUSINESS_REQ_DOMAINS:
                case CacheServiceHelper.CachedConstants.BUSINESS_REQ_OBJECTIVES:
                case CacheServiceHelper.CachedConstants.SECTORS:
                case CacheServiceHelper.CachedConstants.DEPARTMENTS:
                case CacheServiceHelper.CachedConstants.SECTIONS:
                case CacheServiceHelper.CachedConstants.BASE_SERVICES:
                case CacheServiceHelper.CachedConstants.SERVICE_CLASSIFICATIONS:
                case CacheServiceHelper.CachedConstants.SERVICE_TYPES:
                case CacheServiceHelper.CachedConstants.SERVICE_PACKAGES:
                case CacheServiceHelper.CachedConstants.SERVICE_MODES:
                case CacheServiceHelper.CachedConstants.SERVICE_AVGPROCESSINGTIMES:
                case CacheServiceHelper.CachedConstants.SERVICE_SERVING_TIMES:

                case CacheServiceHelper.CachedConstants.SERVICE_RELATIONS:
                case CacheServiceHelper.CachedConstants.SERVICE_PARTNERS:
                case CacheServiceHelper.CachedConstants.SERVICE_BENEFICIARIES:
                case CacheServiceHelper.CachedConstants.SERVICE_FEES:
                case CacheServiceHelper.CachedConstants.SERVICE_PAYMONT_METHODS:
                case CacheServiceHelper.CachedConstants.SERVICE_OUTPUTS:
                case CacheServiceHelper.CachedConstants.SERVICE_REQUIREMENTS_INDIVIDUALS:
                case CacheServiceHelper.CachedConstants.SERVICE_REQUIREMENTS_COMPANIES:
                case CacheServiceHelper.CachedConstants.SERVICE_TEMRMS_CONDITIONS:
                case CacheServiceHelper.CachedConstants.SERVICE_DELIVIRY_CHANNELS:
                case CacheServiceHelper.CachedConstants.SERVICE_PROCEDURES:
                case CacheServiceHelper.CachedConstants.SUPPORTING_DOCUMENTS:
                case CacheServiceHelper.CachedConstants.INSPECTION_SITE_TYPE:
                case CacheServiceHelper.CachedConstants.INSPECTION_SITE:
                case CacheServiceHelper.CachedConstants.NEW_INSPECTION_SITE:
                case CacheServiceHelper.CachedConstants.INSPECTION_TYPE:
                case CacheServiceHelper.CachedConstants.INSPECTION_TYPE_FOR_NEW_SITE:
                case CacheServiceHelper.CachedConstants.INSPECTION_CRITERIA_CATEGORY:
                case CacheServiceHelper.CachedConstants.SERVICE_CATALOGUE_STEP_CODES:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_SERVICES:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_CUTOMER_TYPES:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_VISIT_CATEGORY:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_VISIT_OUTCOMES:
                    return this.GetCachedLookup(lookupCode);
                case CacheServiceHelper.CachedConstants.SUB_SERVICES:
                    return this.GetAllSubServices(lookupCode);
                case CacheServiceHelper.CachedConstants.BUSINESS_OWNERS:
                    return this.GetAllDepartments(lookupCode);
                default:
                    return new List<LookupContainer>();

            }
        }

        public List<LookupContainer> GetCachedLookup(string lookupCode)
        {

            if (_cacheService.GetCachedValue<List<LookupContainer>>(lookupCode) == null)
            {
                //Not found

                using (LookupsBusinessLogic lookupsBusinessLogic = new LookupsBusinessLogic())
                {
                    List<LookupContainer> lookupContainers = lookupsBusinessLogic.GetAllByLookupCode(lookupCode, -1);

                    if (lookupContainers != null)
                    {
                        _cacheService.SetCachedValue(lookupCode,
                            lookupContainers, new TimeSpan(365, 0, 0, 0));
                    }
                }
                
            }

            return _cacheService.GetCachedValue<List<LookupContainer>>(lookupCode);

        }

        public List<BaseEntity> FilterCachedLookup(List<LookupContainer> lookupList, string? searchText, string? Id, string? parentId = null)
        {
            if(string.IsNullOrEmpty(searchText) && string.IsNullOrEmpty(Id) && string.IsNullOrEmpty(parentId))
                return lookupList.ToList<BaseEntity>();

            if(!string.IsNullOrEmpty(parentId))
                lookupList = lookupList.Where(item => item.ParentValue == parentId).ToList();
            
            if(!string.IsNullOrEmpty(Id))
                lookupList = lookupList.Where(item => item.Value == Id).ToList();
            
            if(!string.IsNullOrEmpty(searchText))
                lookupList = lookupList.Where(item => item.Text.ToLower().IndexOf(searchText) != -1).ToList();

            return lookupList.ToList<BaseEntity>();

        }

        public List<LookupContainer> GetAllSubServices(string lookupCode)
        {
            using (ServiceCatalogueItemBusinessLogic serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic())
            {
                List<LookupContainer> lookupContainers = serviceCatalogueItemBusinessLogic.GetAllServices(); // TODO Rihab
                return lookupContainers;
            }
        }

        public List<LookupContainer> GetAllDepartments(string lookupCode)
        {

            if (_cacheService.GetCachedValue<List<LookupContainer>>(lookupCode) == null)
            {
                //Not found

                using (OrganizationDepartmentBusinessLogic lookupsBusinessLogic = new OrganizationDepartmentBusinessLogic())
                {
                    List<LookupContainer> lookupContainers = lookupsBusinessLogic.GetAllDepartments(-1);

                    if (lookupContainers != null)
                    {
                        _cacheService.SetCachedValue(lookupCode,
                            lookupContainers, new TimeSpan(365, 0, 0, 0));
                    }
                }
            }

           return _cacheService.GetCachedValue<List<LookupContainer>>(lookupCode);
        }

        public string GetBusinessConfiguration(string businessCode) 
        {
            string lookupCode = CacheServiceHelper.CachedConstants.BUSINESS_CONFIGURATIONS;
            if (_cacheService.GetCachedValue<List<BaseEntity>>(lookupCode) == null)
            {
                using (BusinessConfigurationBusinessLogic businessConfigurationBusinessLogic = new BusinessConfigurationBusinessLogic())
                {
                    var allData = businessConfigurationBusinessLogic.GetAll();
                    if (allData != null && allData.Count != 0)
                    {
                        _cacheService.SetCachedValue(lookupCode,
                            allData, new TimeSpan(365, 0, 0, 0));
                    }
                }
            }

            var cachedLookup = _cacheService.GetCachedValue<List<BusinessConfiguration>>(lookupCode)
                                            .SingleOrDefault(userModule => userModule.BusinessTypeCode == businessCode);



           return cachedLookup.ConfigurationObject;
        }






    }
}
