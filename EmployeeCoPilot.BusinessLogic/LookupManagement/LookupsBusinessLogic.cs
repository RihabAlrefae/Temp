using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.LookupManagement
{
    public class LookupsBusinessLogic : BaseBusinessLogic
    {
        public LookupsBusinessLogic()
        {
        }

        public LookupsBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
        {
        }

        public List<LookupContainer> GetAllByLookupCode(string lookupCode, int operatingUserAccountId)
        {
            List<BaseEntity> baseEntities = new List<BaseEntity>();
            List<LookupContainer> lookupContainers = new List<LookupContainer>();
            switch (lookupCode)
            {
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
                case CacheServiceHelper.CachedConstants.BUSINESS_OWNERS:
                case CacheServiceHelper.CachedConstants.SERVICE_CLASSIFICATIONS:
                case CacheServiceHelper.CachedConstants.SERVICE_TYPES:
                case CacheServiceHelper.CachedConstants.SERVICE_PACKAGES:
                case CacheServiceHelper.CachedConstants.SERVICE_MODES:
                case CacheServiceHelper.CachedConstants.SERVICE_AVGPROCESSINGTIMES:
                case CacheServiceHelper.CachedConstants.SERVICE_SERVING_TIMES:
                case CacheServiceHelper.CachedConstants.SERVICE_PARTNERS:
                case CacheServiceHelper.CachedConstants.SERVICE_RELATIONS:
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
                case CacheServiceHelper.CachedConstants.INSPECTION_TYPE:
                case CacheServiceHelper.CachedConstants.INSPECTION_TYPE_FOR_NEW_SITE:
                case CacheServiceHelper.CachedConstants.INSPECTION_CRITERIA_CATEGORY:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_SERVICES:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_CUTOMER_TYPES:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_VISIT_CATEGORY:
                case CacheServiceHelper.CachedConstants.APPOINTMENT_VISIT_OUTCOMES:
                    baseEntities = this.GetGeneralLookupValues(lookupCode);
                    foreach (var entity in baseEntities)
                    {
                        lookupContainers.Add(new LookupContainer
                        {
                            Text = ((GeneralLookup)entity).NameAr,
                            TextEnglish = ((GeneralLookup)entity).NameEn,
                            Value = ((GeneralLookup)entity).GetIdentity().ToString(),
                            ParentValue = ((GeneralLookup)entity).ParentGeneralLookupID.HasValue ? ((GeneralLookup)entity).ParentGeneralLookupID.ToString() : "",
                            Code = ((GeneralLookup)entity).Code.ToString(),
                            LookupOrder = ((GeneralLookup)entity).LookupOrder,
                        });
                    }
                    break;
                case CacheServiceHelper.CachedConstants.SERVICE_CATALOGUE_STEP_CODES:
                    baseEntities = this.GetGeneralLookupValues(lookupCode);
                    foreach (var entity in baseEntities)
                    {
                        lookupContainers.Add(new LookupContainer
                        {
                            Text = ((GeneralLookup)entity).NameAr,
                            TextEnglish = ((GeneralLookup)entity).NameEn,
                            Value = ((GeneralLookup)entity).Code.ToString(),
                            ParentValue = ((GeneralLookup)entity).ParentGeneralLookupID.HasValue ? ((GeneralLookup)entity).ParentGeneralLookupID.ToString() : "",
                            Code = ((GeneralLookup)entity).Code.ToString(),
                            LookupOrder = ((GeneralLookup)entity).LookupOrder,
                        });
                    }
                    break;
                case CacheServiceHelper.CachedConstants.INSPECTION_SITE:
                case CacheServiceHelper.CachedConstants.NEW_INSPECTION_SITE:
                    baseEntities = this.GetInspectionSiteLookup(lookupCode);
                    foreach (var entity in baseEntities)
                    {
                        lookupContainers.Add(new LookupContainer
                        {
                            Text = ((InspectionSiteLookup)entity).NameAr,
                            TextEnglish = ((InspectionSiteLookup)entity).NameEn,
                            Value = ((InspectionSiteLookup)entity).GetIdentity().ToString(),
                            ParentValue = ((InspectionSiteLookup)entity).InspectionSiteTypeID.ToString(),
                            Code = ((InspectionSiteLookup)entity).Code.ToString(),
                            LookupOrder = 1,
                        });
                    }
                    break;
                default:
                    return null;
            }

            return lookupContainers;
        }

        private List<BaseEntity> GetGeneralLookupValues(string lookupCode)
        {
            return this.Context.GeneralLookups.Where(l => l.LookupCode == lookupCode).OrderBy(l => l.LookupOrder).ToList<BaseEntity>();
        }

        public List<BaseEntity> GetInspectionSiteLookup(string lookupCode)
        {
            bool certifiedSite = false;
            if (lookupCode == CacheServiceHelper.CachedConstants.INSPECTION_SITE)
                certifiedSite = true;
            if (lookupCode == CacheServiceHelper.CachedConstants.NEW_INSPECTION_SITE)
                certifiedSite = false;

            return this.Context.InspectionSiteLookups.Where(l => l.IsActive && l.IsSiteCertified == certifiedSite).ToList<BaseEntity>();
            
        }
    }
}
