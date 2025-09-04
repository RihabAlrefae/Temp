using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;

public class InspectionVisitCriteriaBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService { get; set; }

    public InspectionVisitCriteriaBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    { }

    public InspectionVisitCriteriaBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }
    public InspectionVisitCriteriaBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    public InspectionVisitCriteriaBusinessLogic() : base() { }

    public InspectionVisitCriteria? Get(int inspectionVisitID, int criteriaConfigurationID)
    {
        InspectionVisitCriteriaDataAccess inspectionVisitCriteriaDataAccess = new InspectionVisitCriteriaDataAccess(Context);
        return inspectionVisitCriteriaDataAccess.GetByVisitAndCriteriaConfiguration(inspectionVisitID, criteriaConfigurationID);
    }

    public List<BaseEntity> GetInspectionVisitCriteriasAssessments(int inspectionVisitID, int supportingDocumentLookupID)
    {
        var criteriaConfigurationAndValues = GetInspectionCriteriaValuesAndConfigurations(inspectionVisitID);
        var inspectionVisitBusinessLogic = new InspectionVisitBusinessLogic(Context, BusinessValidationResults);
        var visit = inspectionVisitBusinessLogic.Get(inspectionVisitID, -1) as VW_INSPECTION_VISIT;
        var inspectionCriteriaConfigurations = criteriaConfigurationAndValues.Item1;
        var inspectionVisitCriterias = criteriaConfigurationAndValues.Item2;

        var businessEntityDocumentBusinessLogic = new BusinessEntityDocumentBusinessLogic(Context, BusinessValidationResults);

        var lookupManager = new LookupManager(_cacheService);
        var allInspectionCriteriaCategories = lookupManager.GetAllByLookupCode(CachedConstants.INSPECTION_CRITERIA_CATEGORY);


        var criteriasByCategory = inspectionCriteriaConfigurations.GroupBy(c => c.InspectionCategoryID);
        var result = new List<InspectionVisitCriteriaAssessmentResult>
        {
            new InspectionVisitCriteriaAssessmentResult
            {
                InspectionVisitID = inspectionVisitID,
                Categories = new List<InspectionVisitCriteriaCategoryDto>()
            }
        };

        foreach (var category in criteriasByCategory)
        {
            var inspectionVisitCriteriaCategoryDto = new InspectionVisitCriteriaCategoryDto();
            inspectionVisitCriteriaCategoryDto.InspectionCriteriaCategoryID = category.Key;
            inspectionVisitCriteriaCategoryDto.NameArabic = allInspectionCriteriaCategories.First(l => l.Value == category.Key.ToString()).Text;
            inspectionVisitCriteriaCategoryDto.NameEnglish = allInspectionCriteriaCategories.First(l => l.Value == category.Key.ToString()).TextEnglish;
            inspectionVisitCriteriaCategoryDto.InspectionCategoryCriterias = new List<InspectionVisitCriteriaDto>();

            decimal categoryAssessment = 0.0m;
            decimal LastCategoryAssessment = 0.0m;
            var categoryCriteriasConfiguration = inspectionCriteriaConfigurations.Where(c => c.InspectionCategoryID == category.Key).OrderBy(c => c.CriteriaOrderInCategory);
            decimal totalWeight = inspectionCriteriaConfigurations.Sum(c => c.Weight); // Calculate 
            foreach (var criteriaConfiguration in categoryCriteriasConfiguration)
            {
                var visitCriteriaDto = new InspectionVisitCriteriaDto();
                visitCriteriaDto.NameAr = criteriaConfiguration.NameAr;
                visitCriteriaDto.NameEn = criteriaConfiguration.NameEn;
                visitCriteriaDto.IsFollowupVisit = visit?.IsFollowup;
                visitCriteriaDto.DescriptionAr = criteriaConfiguration.DescriptionAr;
                visitCriteriaDto.DescriptionEn = criteriaConfiguration.DescriptionEn;
                visitCriteriaDto.ComplianceTypeCode = criteriaConfiguration.ComplianceTypeCode;
                visitCriteriaDto.InspectionCategoryID = criteriaConfiguration.InspectionCategoryID;
                visitCriteriaDto.CriteriaConfiguredWeight = (Math.Truncate(criteriaConfiguration.Weight * 1000) / 1000).ToString("F3");
                decimal categoryCriteriasWeightSum = categoryCriteriasConfiguration.Sum(c => c.Weight);
                visitCriteriaDto.CriteriaWeightWithinCategory = criteriaConfiguration.Weight / categoryCriteriasWeightSum;
                visitCriteriaDto.CriteriaWeightWithinTotal = criteriaConfiguration.Weight / totalWeight;

                var visitCriteria = inspectionVisitCriterias.First(vc => vc.InspectionCriteriaConfigurationID == criteriaConfiguration.InspectionCriteriaConfigurationID);
                visitCriteriaDto.InspectionVisitCriteriaID = visitCriteria.InspectionVisitCriteriaID;
                visitCriteriaDto.Note = visitCriteria.Notes;
                var visitCriteriaAttachments = businessEntityDocumentBusinessLogic.GetByBusinessEntityAndSupportingLookupID(visitCriteria.InspectionVisitCriteriaID, supportingDocumentLookupID, -1);
                if (visitCriteriaAttachments != null && visitCriteriaAttachments.Count != 0)
                {
                    visitCriteriaDto.Attachments = new List<InspectionVisitCriteriaAttachmentDto>();
                    foreach (var attachment in visitCriteriaAttachments)
                    {
                        visitCriteriaDto.Attachments.Add(new InspectionVisitCriteriaAttachmentDto()
                        {
                            BusinessEntityDocumentID = attachment.BusinessEntityDocumentID,
                            AttachmentFileName = attachment.DocumentPath,
                            IdAttachmentFileName = attachment.DocumentPath!.Replace("\\", ""),
                        });
                    }
                    visitCriteriaDto.AttachmentFileNames = string.Join(",", visitCriteriaDto.Attachments.Select(a => a.AttachmentFileName));
                }

                visitCriteriaDto.CriteriaValue = visitCriteria.Value;
                visitCriteriaDto.CriteriaAssessmentValue = visitCriteriaDto.CriteriaValue.HasValue
                                                                ? (decimal)visitCriteriaDto.CriteriaValue / 5.0m
                                                                : 0.0m;

                visitCriteriaDto.LastCriteriaAssessmentValue = visitCriteria.LastVisitValue.HasValue
                                                                ? (decimal)visitCriteria.LastVisitValue / 5.0m
                                                                : null;

                visitCriteriaDto.CriteriaAssessmentPercentage = Math.Round(visitCriteriaDto.CriteriaAssessmentValue * 100.0m, 2).ToString("0");

                visitCriteriaDto.LastCriteriaAssessmentPercentage = visitCriteriaDto.LastCriteriaAssessmentValue.HasValue ? Math.Round((decimal)visitCriteriaDto.LastCriteriaAssessmentValue * 100.0m, 2).ToString("0") : null;

                inspectionVisitCriteriaCategoryDto.InspectionCategoryCriterias.Add(visitCriteriaDto);

                categoryAssessment += visitCriteriaDto.CriteriaAssessmentValue * visitCriteriaDto.CriteriaWeightWithinCategory;
                LastCategoryAssessment += visitCriteriaDto.LastCriteriaAssessmentValue!=null ? (decimal)visitCriteriaDto.LastCriteriaAssessmentValue * visitCriteriaDto.CriteriaWeightWithinCategory : 0.0m; 
            }
            inspectionVisitCriteriaCategoryDto.CategoryAssessmentValue = categoryAssessment;
            inspectionVisitCriteriaCategoryDto.LastCategoryAssessmentValue = LastCategoryAssessment;
            inspectionVisitCriteriaCategoryDto.CategoryAssessmentPercentage = Math.Round(categoryAssessment * 100.0m, 2).ToString("F2");
            inspectionVisitCriteriaCategoryDto.LastCategoryAssessmentPercentage = Math.Round(LastCategoryAssessment * 100.0m, 2).ToString("F2");

            result[0].Categories.Add(inspectionVisitCriteriaCategoryDto);
        }
        var finalResult = CalcFinalResult(inspectionVisitID, criteriaConfigurationAndValues);
        result[0].TotalAssessmentValue = finalResult;
        result[0].TotalAssessmentPercentage = Math.Round(finalResult * 100.0m, 2).ToString("F2");

        return result.ToList<BaseEntity>();
    }

    public decimal CalcFinalResult(int inspectionVisitID, Tuple<List<InspectionCriteriaConfiguration>, List<InspectionVisitCriteria>>? criteriaConfigurationAndValues)
    {
        if (criteriaConfigurationAndValues == null)
        {
            criteriaConfigurationAndValues = GetInspectionCriteriaValuesAndConfigurations(inspectionVisitID);
        }
        var inspectionCriteriaConfigurations = criteriaConfigurationAndValues.Item1;
        var inspectionVisitCriterias = criteriaConfigurationAndValues.Item2;

        decimal fullAssessment = 0.0m;
        decimal totalWeight = inspectionCriteriaConfigurations.Sum(c => c.Weight); // Calculate 
        foreach (var criteriaConfiguration in inspectionCriteriaConfigurations)
        {
            var visitCriteria = inspectionVisitCriterias.First(vc => vc.InspectionCriteriaConfigurationID == criteriaConfiguration.InspectionCriteriaConfigurationID);

            var criteriaAssessmentValue = visitCriteria.Value.HasValue
                                                               ? (decimal)visitCriteria.Value / 5.0m
                                                               : 0.0m;
            decimal weightFactor = criteriaConfiguration.Weight / totalWeight;

            fullAssessment += criteriaAssessmentValue * weightFactor;
        }

        return fullAssessment;
    }

    private Tuple<List<InspectionCriteriaConfiguration>, List<InspectionVisitCriteria>> GetInspectionCriteriaValuesAndConfigurations(int inspectionVisitID)
    {
        InspectionVisitCriteriaDataAccess inspectionVisitCriteriaDataAccess = new InspectionVisitCriteriaDataAccess(Context);
        var inspectionVisitCriterias = inspectionVisitCriteriaDataAccess.GetInspectionVisitCriterias(inspectionVisitID);

        var inspectionCriteriaConfigurationBusinessLogic = new InspectionCriteriaConfigurationBusinessLogic(Context, BusinessValidationResults);
        var inspectionCriteriaConfigurationIds = inspectionVisitCriterias.Select(c => c.InspectionCriteriaConfigurationID).ToArray();
        var inspectionCriteriaConfigurations = inspectionCriteriaConfigurationBusinessLogic.GetInspectionCriteriaConfigurationsByIds(inspectionCriteriaConfigurationIds);

        return Tuple.Create(inspectionCriteriaConfigurations, inspectionVisitCriterias);
    }

    public List<InspectionVisitCriteria> GetInspectionVisitCriterias(int inspectionVisitID)
    {
        InspectionVisitCriteriaDataAccess inspectionVisitCriteriaDataAccess = new InspectionVisitCriteriaDataAccess(Context);
        return inspectionVisitCriteriaDataAccess.GetInspectionVisitCriterias(inspectionVisitID);
    }

    public List<BaseEntity> ConvertToListModel(FormContent formContent, string formCode, int inspectionVisitId, int supportingDocumentLookupID)
    {

        InspectionVisitCriteriaDataAccess inspectionVisitCriteriaDataAccess = new InspectionVisitCriteriaDataAccess(Context);
        var inspectionVisitCriterias = inspectionVisitCriteriaDataAccess.GetInspectionVisitCriterias(inspectionVisitId);


        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIInspectionVisitCriteriaBusinessLogic uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults) as UIInspectionVisitCriteriaBusinessLogic;

        return uibusinessLogicBaseClass.ConvertToListModel(inspectionVisitCriterias, formContent, formCode, supportingDocumentLookupID);

    }


    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        var inspectionVisitCriteria = new InspectionVisitCriteria();
        return inspectionVisitCriteria;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public BaseEntity InitNewVisitCriteria(int inspectionVisitId, int inspectionCriteriaConfigurationId)
    {

        return new InspectionVisitCriteria()
        {
            InspectionVisitID = inspectionVisitId,
            InspectionCriteriaConfigurationID = inspectionCriteriaConfigurationId,
            Notes = null,
            AttachmentFiles = null,
            Value = null,
            LastVisitValue = null
        };
    }

    protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        InspectionVisitCriteriaDataAccess inspectionVisitCriteriaDataAccess = new InspectionVisitCriteriaDataAccess(Context);

        return inspectionVisitCriteriaDataAccess.Delete(entity, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        var visitCriteria = entity as InspectionVisitCriteria;
        InspectionVisitCriteriaDataAccess inspectionVisitCriteriaDataAccess = new InspectionVisitCriteriaDataAccess(Context);
        var savedVisitCriteria = inspectionVisitCriteriaDataAccess.Save(entity, operatingUserAccountId);

        var businessEntityDocumentBusinessLogic = new BusinessEntityDocumentBusinessLogic(Context, BusinessValidationResults);


        var visitCriteriaAttachmentsInDB = businessEntityDocumentBusinessLogic.GetByBusinessEntityAndSupportingLookupID(savedVisitCriteria.GetIdentity(), visitCriteria!.SupportingDocumentLookupId, operatingUserAccountId);

        List<string> attachmentsNotExisitInDB = new List<string>();
        // there are attachments uploaded from client
        if (visitCriteria.AttachmentFiles != null)
        {
            // count of existing attachments equal to uploaded one => we have to check then names
            // it means there are uploaded file before .. we need to check the file names is it same or different

            //if(visitCriteriaAttachmentsInDB.Count >= visitCriteria.AttachmentFiles.Count)
            //{
            foreach (var attachmentInDb in visitCriteriaAttachmentsInDB)
            {
                if (visitCriteria.AttachmentFiles.Any(a => a!.Contains(attachmentInDb.DocumentPath!)))
                    continue;

                businessEntityDocumentBusinessLogic.ValidateAndPerformDelete(attachmentInDb, operatingUserAccountId);

            }

            foreach (var attachmentFromClient in visitCriteria.AttachmentFiles)
            {
                if (visitCriteriaAttachmentsInDB.Any(a => a!.DocumentPath!.Contains(attachmentFromClient)))
                    continue;

                BusinessEntityDocument businessEntityDocument;

                businessEntityDocument = (businessEntityDocumentBusinessLogic.InitializeNewEntity(operatingUserAccountId, new Dictionary<string, object> { { "OperationType", "Save" } }) as BusinessEntityDocument)!;
                businessEntityDocument!.SupportingDocumentID = visitCriteria!.SupportingDocumentLookupId;
                businessEntityDocument!.DocumentPath = attachmentFromClient;
                businessEntityDocument!.BusinessEntityID = savedVisitCriteria.GetIdentity();
                businessEntityDocument!.BusinessTypeCode = BusinesTypeCodes.INSPECTION;
                businessEntityDocument!.IsActive = true;
                businessEntityDocumentBusinessLogic.ValidateAndPerformSave(businessEntityDocument, operatingUserAccountId);
            }
            //}
            //else
            //{

            //}

        }
        else
        {
            foreach (var attachmentInDb in visitCriteriaAttachmentsInDB)
            {
                businessEntityDocumentBusinessLogic.ValidateAndPerformDelete(attachmentInDb, operatingUserAccountId);
            }
        }

        //BusinessEntityDocument businessEntityDocument;
        //if (visitCriteriaAttachmentsInDB != null ) // exist in db
        //{
        //    if(!string.IsNullOrEmpty(visitCriteria!.AttachmentFiles)) // update
        //    {
        //        visitCriteriaAttachmentsInDB!.DocumentPath = visitCriteria!.AttachmentFiles;
        //        visitCriteriaAttachmentsInDB!.BusinessTypeCode = BusinesTypeCodes.INSPECTION;
        //        businessEntityDocumentBusinessLogic.ValidateAndPerformSave(visitCriteriaAttachmentsInDB, operatingUserAccountId);
        //    }
        //    else // delete
        //    {
        //        businessEntityDocumentBusinessLogic.ValidateAndPerformDelete(visitCriteriaAttachmentsInDB, operatingUserAccountId);
        //    }
        //}
        //else
        //{
        //    if (!string.IsNullOrEmpty(visitCriteria!.AttachmentFiles)) // new
        //    {
        //        businessEntityDocument = (businessEntityDocumentBusinessLogic.InitializeNewEntity(operatingUserAccountId, new Dictionary<string, object> { { "OperationType", "Save" } }) as BusinessEntityDocument)!;
        //        businessEntityDocument!.SupportingDocumentID = visitCriteria!.SupportingDocumentLookupId;
        //        businessEntityDocument!.DocumentPath = visitCriteria!.AttachmentFiles;
        //        businessEntityDocument!.BusinessEntityID = savedVisitCriteria.GetIdentity();
        //        businessEntityDocument!.BusinessTypeCode = BusinesTypeCodes.INSPECTION;
        //        businessEntityDocument!.IsActive = true;
        //        businessEntityDocumentBusinessLogic.ValidateAndPerformSave(businessEntityDocument, operatingUserAccountId);

        //    }

        //}
        return visitCriteria;
    }
}
