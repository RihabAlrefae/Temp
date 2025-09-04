using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement.VisitTimeSchedulingHelper;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using System.Collections.Generic;
using System.Text.Json;
using static Azure.Core.HttpHeader;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;

public class InspectionVisitBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService { get; set; }

    public InspectionVisitBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    { }
    public InspectionVisitBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public InspectionVisitBusinessLogic() : base() { }

    public InspectionVisitBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public BaseEntity GetForEdit(int id, int operatingUserAccountId)
    {
        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);

        return entityDataAccess.GetForEdit(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        bool _isnew = entity.IsNew;

        InspectionVisitDataAccess inspectionVisitDataAccess = new InspectionVisitDataAccess(Context);

        var createdEntity = inspectionVisitDataAccess.Save(entity, operatingUserAccountId) as InspectionVisit;

        if (_isnew)
        {
            createdEntity.WorkflowInstanceID = StartWorkflow(createdEntity, operatingUserAccountId);
        }
        return createdEntity;
    }

    public override string BuildURL(string successURL, BaseEntity baseEntity, int operatingUserAccountId)
    {
        var inspectionVisit = baseEntity as InspectionVisit;
        if (inspectionVisit != null || inspectionVisit!.WorkflowInstanceID != null && inspectionVisit.WorkflowInstanceID != 0)
        {
            successURL = successURL.Replace("{ObjectID}", inspectionVisit.WorkflowInstanceID.ToString());
        }
        return successURL;
    }

    private int StartWorkflow(InspectionVisit createdEntity, int operatingUserAccountId)
    {
        WorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);

        string businessTypeCode = WorkflowDefinitionCode.NEW_INSPECTION_VISIT;

        StartWorkflowContainer startWorkflowContainer = new StartWorkflowContainer
        {
            DefinitionCode = businessTypeCode,
            BusinessEntityId = createdEntity.GetIdentity(),
            StepOwnerUserAccountID = createdEntity.InspectorUserAccountID
        };
        return workflowEngine.StartWorkflowByCode(startWorkflowContainer, operatingUserAccountId);
    }

    public void CompleteVisit(InspectionVisit inspectionVisit, int operatingUserAccountId)
    {
        var inspectionVisitCriteriaBusinessLogic = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults);
        inspectionVisit.CompletedDate = DateTime.Now;
        var finalResult = inspectionVisitCriteriaBusinessLogic.CalcFinalResult(inspectionVisit.InspectionVisitID, null);
        inspectionVisit.FinalResultPercentage = Math.Round(finalResult * 100.0m, 2);

        ValidateAndPerformSave(inspectionVisit, operatingUserAccountId);
    }

    public void CancelVisit(InspectionVisit inspectionVisit, int operatingUserAccountId)
    {
        var inspectionVisitCriteriaBusinessLogic = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults);
        inspectionVisit.CompletedDate = DateTime.Now;
        inspectionVisit.FinalResultPercentage = null;

        ValidateAndPerformSave(inspectionVisit, operatingUserAccountId);
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        InspectionVisitDataAccess inspectionVisitDataAccess = new InspectionVisitDataAccess(Context);
        var inspectionVisit = (InspectionVisit)entity;
        List<BusinessValidationResult> businessValidationResults = new List<BusinessValidationResult>();
        var lookupManager = new LookupManager(_cacheService);
        var inspectionConfiguration = GetInspectionBusinessConfiguration();
        if (inspectionVisit.CompletedDate == null)
        {
            // inspection visit not completed so always we have to check timing business validations.
            if (inspectionVisit.ScheduledDate.DayOfWeek == DayOfWeek.Saturday ||
                inspectionVisit.ScheduledDate.DayOfWeek == DayOfWeek.Sunday)
            {
                businessValidationResults.Add(new BusinessValidationResult()
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_INSPECTION_VISTI_SCHEDULED_DATE_IN_WEEKEND",
                    LocalizedNeeded = true,
                    ValidationText = "لا يمكن جدولة المواعيد في عطلات نهاية الأسبوع. يرجى اختيار تاريخ آخر",
                });
            }
            if (inspectionVisit.ScheduledDate < DateOnly.FromDateTime(DateTime.Now))
            {
                businessValidationResults.Add(new BusinessValidationResult()
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_INSPECTION_VISTI_SCHEDULED_DATE_IN_PAST",
                    LocalizedNeeded = true,
                    ValidationText = "لا يمكن جدولة الزيارة في تاريخ مضى.",
                });
            }

            //var inspectionSiteLookupBusinessLogic = new InspectionSiteLookupBusinessLogic(Context, businessValidationResults);
            //var inspectionSite = inspectionSiteLookupBusinessLogic.Get(inspectionVisit.InspectionSiteID, operatingUserAccountId) as InspectionSiteLookup;
            //if (inspectionSite != null)
            //{
            //    // visit for new site
            //    var isFollowupVisit = inspectionVisit.IsFollowup.HasValue ? bool.Parse(inspectionVisit.IsFollowup!.ToString()) : false;
            //    if (!inspectionSite.IsSiteCertified && !isFollowupVisit)
            //    {
            //        // get all visits for requested inspection site
            //        var previousSiteVisits = inspectionVisitDataAccess.GetSiteInspectionVisitsList(inspectionVisit.InspectionSiteID);

            //        // get inspection types for requested inspection site type
            //        var inspectionTypesForNewSites = lookupManager.GetAllByLookupCode(CachedConstants.INSPECTION_TYPE_FOR_NEW_SITE);
            //        inspectionTypesForNewSites = lookupManager.FilterCachedLookup(inspectionTypesForNewSites, null, null, inspectionVisit.InspectionSiteTypeID.ToString()).OfType<LookupContainer>().ToList();


            //        if (previousSiteVisits != null && previousSiteVisits.Count == 0) { 
            //            // the requested inspection type should be the first inspection lookup types
            //            var firstInspectionTypeMustDoIt = inspectionTypesForNewSites.First(t => t.LookupOrder == 1);
            //            if (inspectionVisit.InspectionTypeID.ToString() != firstInspectionTypeMustDoIt.Value)
            //            {
            //                businessValidationResults.Add(new BusinessValidationResult()
            //                {
            //                    ValidationType = ValidationResultType.Error,
            //                    ValidationCode = "ERROR_ADD_VISIT_FOR_NEW_SITE_FIRST_VISIT_NOT_SCHEDLUED_BEFORE",
            //                    LocalizedNeeded = true,
            //                    ValidationText = string.Format($"لم يتم جدولة زيارة أولى للمركز المطلوب من قبل"),
            //                    ArabicDelimetersValues = new List<string> {  },
            //                    EnglishDelimetersValues = new List<string> {  },
            //                });
            //            }
            //        }
            //        else
            //        {
            //            // visit for new site is not
            //            var siteVisitForSameInspectionType = previousSiteVisits.FirstOrDefault(v => v.InspectionTypeID == inspectionVisit.InspectionTypeID);
            //            if (siteVisitForSameInspectionType != null)
            //            {
            //                businessValidationResults.Add(new BusinessValidationResult()
            //                {
            //                    ValidationType = ValidationResultType.Error,
            //                    ValidationCode = "ERROR_ADD_VISIT_FOR_NEW_SITE_SAME_INSPECTION_TYPE_SCHEDLUED_BEFORE",
            //                    LocalizedNeeded = true,
            //                    ValidationText = string.Format($"يوجد زيارة <b> {0} </b> مدرجة مسبقاً للمركز <b> {1} </b>"),
            //                    ArabicDelimetersValues = new List<string> { siteVisitForSameInspectionType.ArabicInspectionTypeName, siteVisitForSameInspectionType.ArabicInspectionSiteName },
            //                    EnglishDelimetersValues = new List<string> { siteVisitForSameInspectionType.EnglishInspectionTypeName!, siteVisitForSameInspectionType.EnglishInspectionSiteName! },
            //                });
            //            }else
            //            {
            //                var lastSiteVisitInspection = previousSiteVisits.Last();
            //                var requestedInspectionType = inspectionTypesForNewSites.First(v => v.Value == inspectionVisit.InspectionTypeID.ToString());
            //                var newInspectionTypeOrder = requestedInspectionType.LookupOrder;
            //                var lastInspectionTypeOrder = inspectionTypesForNewSites.First(v => v.Value == lastSiteVisitInspection.InspectionTypeID.ToString()).LookupOrder;
                           
            //                // اذا كانت آخر زيارة غير مكتملة
            //                if ((lastInspectionTypeOrder + 1) != newInspectionTypeOrder)
            //                {
            //                    businessValidationResults.Add(new BusinessValidationResult()
            //                    {
            //                        ValidationType = ValidationResultType.Error,
            //                        ValidationCode = "ERROR_ADD_VISIT_FOR_NEW_SITE_INSPECTION_TYPE_NOT_IN_CORRECT_ORDER",
            //                        LocalizedNeeded = true,
            //                        ValidationText = string.Format($"آخر زيارة غير مكتملة للمركز (<b> {0} </b>) هي (<b> {1} </b>). لا يمكن جدولة الزيارة (<b> {2} </b>)."),
            //                        ArabicDelimetersValues = new List<string> { lastSiteVisitInspection.ArabicInspectionSiteName, lastSiteVisitInspection.ArabicInspectionTypeName, requestedInspectionType.Text },
            //                        EnglishDelimetersValues = new List<string> { lastSiteVisitInspection.EnglishInspectionSiteName!, lastSiteVisitInspection.EnglishInspectionTypeName!, requestedInspectionType.TextEnglish },
            //                    });
            //                }
            //            }
            //        }

            //    }
            //}



            var timeVisitValidator = new TimeVisitValidator();
            if (inspectionVisit.ScheduledDate.DayOfWeek != DayOfWeek.Saturday &&
               inspectionVisit.ScheduledDate.DayOfWeek != DayOfWeek.Sunday)
            {
                var officialScheduledDateStartTime = inspectionConfiguration.InspectionTimingConfiguration.First(i => i.Day == inspectionVisit.ScheduledDate.DayOfWeek).StartTime;
                var officialScheduledDateEndTime = inspectionConfiguration.InspectionTimingConfiguration.First(i => i.Day == inspectionVisit.ScheduledDate.DayOfWeek).EndTime;
                businessValidationResults.AddRange(timeVisitValidator.ValidateVisitTime(inspectionVisit.ScheduledTimeStart, inspectionVisit.ScheduledTimeEnd, officialScheduledDateStartTime, officialScheduledDateEndTime));
            }

            // get inspection site visits in same date
            var siteVisitsList = inspectionVisitDataAccess.GetActiveSiteInspectionVisitsList((int)inspectionVisit.InspectionSiteID, inspectionVisit.InspectionTypeID, inspectionVisit.ScheduledDate);
            // remove requested inspection visit if it is in edit mode.
            if (!inspectionVisit.IsNew)
                siteVisitsList = siteVisitsList.Where(v => v.InspectionVisitID != inspectionVisit.InspectionVisitID).ToList();
            if (siteVisitsList.Count > 0)
            {
                timeVisitValidator = new TimeVisitValidator(siteVisitsList);
                var validationResult = timeVisitValidator.ValidateVisitTimeWithCurrentVisits(inspectionVisit.ScheduledTimeStart, inspectionVisit.ScheduledTimeEnd, inspectionConfiguration.VisitsTimeSpan, "SITE");
                if (validationResult != null)
                    businessValidationResults.Add(validationResult);
            }
            

            // get inspector visits in same date
            var inspectorVisitsList = inspectionVisitDataAccess.GetActiveInspectorInspectionVisitsList(inspectionVisit.InspectorUserAccountID, inspectionVisit.ScheduledDate);
            if (!inspectionVisit.IsNew)
                inspectorVisitsList = inspectorVisitsList.Where(v => v.InspectionVisitID != inspectionVisit.InspectionVisitID).ToList();
            if (inspectorVisitsList.Count > 0)
            {
                timeVisitValidator = new TimeVisitValidator(inspectorVisitsList);
                var validationResult = timeVisitValidator.ValidateVisitTimeWithCurrentVisits(inspectionVisit.ScheduledTimeStart, inspectionVisit.ScheduledTimeEnd, inspectionConfiguration.VisitsTimeSpan, "INSPECTOR");
                if (validationResult != null)
                    businessValidationResults.Add(validationResult);
            }

        }
        else
        {
            // inspection visit completed  then i have to get 
            if (inspectionVisit.FinalResultPercentage != null)
            {
                var inspectionVisitCriteriaBusinessLogic = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults);
                var visitCriterias = inspectionVisitCriteriaBusinessLogic.GetInspectionVisitCriterias(inspectionVisit.InspectionVisitID);

                var NotAssessed = visitCriterias.Where(c => c.Value == null);
                if (NotAssessed.Count() > 0)
                {
                    var inspectionCriteriaConfigurationBusinessLogic = new InspectionCriteriaConfigurationBusinessLogic(Context, BusinessValidationResults);
                    var visitCriteriasConfigurations = inspectionCriteriaConfigurationBusinessLogic.GetInspectionCriteriaConfigurationsByIds(NotAssessed.Select(c => c.InspectionCriteriaConfigurationID).ToArray()).OrderBy(c => c.InspectionCategoryID);

                    var inspectionCategoryItems = lookupManager.GetAllByLookupCode(CachedConstants.INSPECTION_CRITERIA_CATEGORY);

                    var formattedItems = "<ol>";
                    foreach (var categoryId in visitCriteriasConfigurations.Select(c => c.InspectionCategoryID).Distinct().ToArray())
                    {
                        formattedItems += "<li>";
                        formattedItems += inspectionCategoryItems.First(l => l.Value == categoryId.ToString()).Text;
                        var categoryCriterias = visitCriteriasConfigurations.Where(c => c.InspectionCategoryID == categoryId).Select(item => $"<li>{item.NameAr}</li>");
                        string NotAssessedString = string.Join(Environment.NewLine, categoryCriterias);
                        formattedItems += "<ul>" + NotAssessedString + "</ul>";
                        formattedItems += "</li>";

                    }
                    formattedItems += "</ol>";

                    businessValidationResults.Add(new BusinessValidationResult()
                    {
                        ValidationType = ValidationResultType.Error,
                        ValidationCode = "ERROR_INSPECTION_VISTI_FINALIZE_REQUEST_NOT_ALL_CRITERIAS_ASSESSED",
                        LocalizedNeeded = true,
                        ValidationText = string.Format($"لا يمكن إنهاء الزيارة قبل تقييم جميع المحددات, المحددات التي لم يتم تقييمها {0}"),
                        ArabicDelimetersValues = new List<string> { formattedItems },
                        EnglishDelimetersValues = new List<string> { formattedItems },
                    });
                }
            }
        }

        if (inspectionVisit.IsFollowup == true)
        {
            var lastCompletedVisit = this.GetPreviousCompletedVisit((int)inspectionVisit.InspectionSiteID, inspectionVisit.InspectionTypeID) as VW_INSPECTION_VISIT;
            if (lastCompletedVisit == null)
            {
                businessValidationResults.Add( new BusinessValidationResult {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "NO_PREVIOUS_VISIT_TO_FOLLOWUP",
                    LocalizedNeeded = true,
                    ValidationText = "لا يمكن جدولة زيارة مراجعة لزيارة سابقة غير موجودة, لا يوجد زيارة سابقة لنفس المركز ",
                });
            }
            else if (lastCompletedVisit.FinalResultPercentage >= 100)
            {

                businessValidationResults.Add(new BusinessValidationResult
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "PREVIOUS_VISIT_TO_FOLLOWUP_IS_100",
                    LocalizedNeeded = true,
                    ValidationText = "لا يمكن جدولة زيارة متابعة لأن نتيجة الزيارة السابقة هي 100. يُسمح بجدولة المتابعة فقط للزيارات ذات نتيجة أقل من 100.",
                });
            }

        }
        return businessValidationResults;
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        var newInspectionVisit = new VW_INSPECTION_VISIT();
        newInspectionVisit.ScheduledDate = DateOnly.FromDateTime(DateTime.Today);
        newInspectionVisit.ScheduledTimeStart = new TimeOnly(11, 00);
        newInspectionVisit.ScheduledTimeEnd = new TimeOnly(13, 00);
        return newInspectionVisit;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == ObjectsContants.INSPECTION_VISITS_LIST)
        {
            BaseEntityList serviceCatalogueItemList = new BaseEntityList();

            serviceCatalogueItemList.List = new List<BaseEntity>();

            return serviceCatalogueItemList;
        }
        else
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            InspectionVisit dbEntity = Get(parsedId, operatingUserAccountId) as InspectionVisit;

            if (dbEntity == null)
            {
                return null;
            }
            else
            {
                return dbEntity;
            }
        }
    }


    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        InspectionVisit inspectionVisit = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            inspectionVisit = GetForEdit(int.Parse(objectId), operatingUserAccountId) as InspectionVisit;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            inspectionVisit = new InspectionVisit();
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            inspectionVisit.InspectionVisitID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(inspectionVisit, formContent, formCode, objectId, operatingUserAccountId);

        return inspectionVisit;
    }


    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }

    public BaseEntity PrepareCompletedVisitPDFReport(int inspectionVisitId,int WorkflowDefinitionBusinessTypeID, int operatingUserAccountId)
    {
        var pdfReportObj = new CompletedInspectionVisitPDFReportDTO();

        var inspectionVisit = Get(inspectionVisitId, operatingUserAccountId) as VW_INSPECTION_VISIT;
        pdfReportObj.ArabicInspectionSiteTypeName = inspectionVisit!.ArabicInspectionSiteTypeName;
        pdfReportObj.ArabicInspectionSiteName = inspectionVisit!.ArabicInspectionSiteName;
        pdfReportObj.ArabicInspectionTypeName = inspectionVisit!.ArabicInspectionTypeName;
        pdfReportObj.ArabicInspectorName = inspectionVisit!.ArabicInspectorName;
        pdfReportObj.ScheduledDate = inspectionVisit!.ScheduledDate;
        pdfReportObj.CompletedDate = inspectionVisit!.CompletedDate;
        pdfReportObj.FinalResultPercentage = inspectionVisit!.FinalResultPercentage;

        var supportingDocumentBusinessDocument = new SupportingDocumentBusinessLogic(Context, BusinessValidationResults);
        var supportingDocument = (SupportingDocument)supportingDocumentBusinessDocument.GetAllByWorkflowDefinitionBusinessTypeID(WorkflowDefinitionBusinessTypeID, operatingUserAccountId).First();



        var inspectionVisitCriteriaBusinessLogic = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults, _cacheService);
        var assessmentResult = inspectionVisitCriteriaBusinessLogic.GetInspectionVisitCriteriasAssessments(inspectionVisitId, supportingDocument.DocumentTypeID).Cast<InspectionVisitCriteriaAssessmentResult>().ToList();
        
        pdfReportObj.CategoryAssesments = new List<InspectionVisitCriteriaCategoryForPDFDto>();
        foreach (var category in assessmentResult[0].Categories)
        {
            var pdfCategory = new InspectionVisitCriteriaCategoryForPDFDto()
            {
                InspectionCriteriaCategoryID = category.InspectionCriteriaCategoryID,
                NameArabic = category.NameArabic,
                NameEnglish = category.NameEnglish,
                CategoryAssessmentPercentage = category.CategoryAssessmentPercentage,
                InspectionCategoryCriterias = new List<InspectionVisitCriteriaForPDFDto>()
            };

            pdfCategory.InspectionCategoryCriterias = category.InspectionCategoryCriterias.Select(c => new InspectionVisitCriteriaForPDFDto()
            {
                NameAr = c.NameAr,
                NameEn = c.NameEn,
                Note = c.Note,
                CriteriaAssessmentPercentage = c.CriteriaAssessmentPercentage,
                CriteriaConfiguredWeight = c.CriteriaConfiguredWeight
            }).ToList();

            pdfReportObj.CategoryAssesments.Add(pdfCategory);
        }

        return pdfReportObj;
    }

    public InspectionBusinessConfiguration GetInspectionBusinessConfiguration()
    {
        var businessEntityLogic = new LookupManager(_cacheService);
        var inspectionBusinessConfigurationString = businessEntityLogic.GetBusinessConfiguration(BusinesTypeCodes.INSPECTION);
        var inspectionBusinessConfiguration = JsonSerializer.Deserialize<InspectionBusinessConfiguration>(inspectionBusinessConfigurationString);
        return inspectionBusinessConfiguration!;
    }

    public string? GetUserType(int userAccountID)
    {
        var inspectionBusinessConfiguration = GetInspectionBusinessConfiguration();

        if (inspectionBusinessConfiguration.InspectorManager.Contains(userAccountID))
            return InspectionUserType.MANAGER;

        var isInspector = false;

        foreach (var siteTypeConfiguration in inspectionBusinessConfiguration.SiteTypeInspectorConfigurations)
        {
            if (siteTypeConfiguration.InspectorUserAccountIDs.Contains(userAccountID))
            {
                isInspector = true;
                break;
            }
        }
        if (isInspector)
            return InspectionUserType.INSPECTOR;


        return null;

    }

    public List<int> GetInspectionSiteTypeUserResponsibleFor(int userAccountID)
    {
        var inspectionBusinessConfiguration = GetInspectionBusinessConfiguration();

        List<int> inspectionType = new();

        foreach (var siteTypeConfiguration in inspectionBusinessConfiguration.SiteTypeInspectorConfigurations)
        {
            if (siteTypeConfiguration.InspectorUserAccountIDs.Contains(userAccountID))
            {
                inspectionType.Add(siteTypeConfiguration.InspectionSiteTypeID);
            }
        }
        return inspectionType;
    }

    public List<int> GetInspectionSiteTypeUsers(int inspectionSiteType)
    {
        var inspectionBusinessConfiguration = GetInspectionBusinessConfiguration();
        List<int> inspectors = inspectionBusinessConfiguration.InspectorManager.ToList();
        var inspectionSiteTypeConfig = inspectionBusinessConfiguration.SiteTypeInspectorConfigurations.FirstOrDefault(st => st.InspectionSiteTypeID == inspectionSiteType);
        if (inspectionSiteTypeConfig == null)
            return inspectors;
        inspectors.AddRange(inspectionSiteTypeConfig!.InspectorUserAccountIDs.ToList());
        return inspectors;

    }

    public BaseEntity GetPreviousCompletedVisit(int inspectionSiteID, int inspectionTypeID)
    {
        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);
        return entityDataAccess.GetPreviousCompletedVisit(inspectionSiteID, inspectionTypeID);
    }
}
