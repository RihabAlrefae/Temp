using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using Microsoft.EntityFrameworkCore;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;

public class ServiceCatalogueItemBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService { get; set; }

    public ServiceCatalogueItemBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    { }
    public ServiceCatalogueItemBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public ServiceCatalogueItemBusinessLogic() : base() { }

    public ServiceCatalogueItemBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }



    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        ServiceCatalogueItemDataAccess entityDataAccess = new ServiceCatalogueItemDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public BaseEntity GetFullBasicDetails(int id, int operatingUserAccountId)
    {
        ServiceCatalogueItemDataAccess entityDataAccess = new ServiceCatalogueItemDataAccess(Context);

        return entityDataAccess.GetFullBasicDetails(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        //Create New Version
        bool _isnew = entity.IsNew;

        ServiceCatalogueItemDataAccess serviceCatalogueItemDataAccess = new ServiceCatalogueItemDataAccess(Context);

        var createdEntity = serviceCatalogueItemDataAccess.Save(entity, operatingUserAccountId) as ServiceCatalogueItem;

        if (_isnew) // if its new service or Modify Existing service 
        {
            // insert the old details into the new record when modify
            var oldVersion = serviceCatalogueItemDataAccess.GetOldVersion(createdEntity, operatingUserAccountId) as ServiceCatalogueItem;
            if (oldVersion != null)
            {
                createdEntity.WorkflowInstanceID = StartWorkflow(createdEntity, false, operatingUserAccountId);

                var serviceDetailBusinessLogic = new ServiceDetailBusinessLogic(Context, this.BusinessValidationResults, _cacheService);
                var serviceInternalRelationBusinessLogic = new ServiceRelationBusinessLogic(Context, this.BusinessValidationResults);
                var oldServiceDetails = serviceDetailBusinessLogic.GetAllByServiceItemID(oldVersion.GetIdentity(), operatingUserAccountId);
                foreach (var item in oldServiceDetails)
                {
                    ((ServiceDetail)item).ServiceCatalogueItemID = createdEntity.GetIdentity();
                    ((ServiceDetail)item).ServiceDetailID = 0;
                    serviceDetailBusinessLogic.ValidateAndPerformSave(item, operatingUserAccountId);
                }
                var oldServiceInternalRelation = serviceInternalRelationBusinessLogic.GetAllByServiceItemID(oldVersion.GetIdentity(), operatingUserAccountId);
                foreach (var item in oldServiceInternalRelation)
                {
                    ((ServiceRelation)item).ServiceCatalogueItemID = createdEntity.GetIdentity();
                    ((ServiceRelation)item).ServiceRelationID = 0;
                    serviceInternalRelationBusinessLogic.ValidateAndPerformSave(item, operatingUserAccountId);
                }
                return createdEntity;
            }
            createdEntity.WorkflowInstanceID = StartWorkflow(createdEntity, true, operatingUserAccountId);

        }
        //CompareServiceVersions(createdEntity, createdEntity.WorkflowInstanceID, operatingUserAccountId);
        return createdEntity;
    }

    public override string BuildURL(string successURL, BaseEntity baseEntity, int operatingUserAccountId)
    {
        var serviceCatalogueItem = baseEntity as ServiceCatalogueItem;
        if (serviceCatalogueItem != null || serviceCatalogueItem!.WorkflowInstanceID != null && serviceCatalogueItem.WorkflowInstanceID != 0)
        {
            successURL = successURL.Replace("{ObjectID}", serviceCatalogueItem.WorkflowInstanceID.ToString());
        }

        return successURL;
    }

    private int StartWorkflow(ServiceCatalogueItem createdEntity, bool isNewService, int operatingUserAccountId)
    {
        WorkflowEngine workflowEngine = new(Context, BusinessValidationResults, _cacheService);

        ServiceActionType actionType = isNewService ? ServiceActionType.AddNew : ServiceActionType.Modify;
        string workflowDefinitionCode = DetermineWorkflowDefinition(BusinesTypeCodes.SERVICE_CATALOGUE, actionType, operatingUserAccountId);

        StartWorkflowContainer startWorkflowContainer = new()
        {
            DefinitionCode = workflowDefinitionCode, 
            BusinessEntityId = createdEntity.GetIdentity(),
            StepOwnerUserAccountID = operatingUserAccountId
        };

        return workflowEngine.StartWorkflowByCode(startWorkflowContainer, operatingUserAccountId);
    }

    private string DetermineWorkflowDefinition(string businessType, ServiceActionType actionType, int operatingUserAccountId)
    {
        UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new(Context, BusinessValidationResults);
        List<BaseEntity> userRoles = userInSystemRoleBusinessLogic.GetRolesByUserAccountId(operatingUserAccountId, operatingUserAccountId);

        string userRole = string.Empty;
        if (userInSystemRoleBusinessLogic.UserHasRole(userRoles, ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, operatingUserAccountId))
        {
            userRole = ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER;
        }
        else if (userInSystemRoleBusinessLogic.UserHasRole(userRoles, ServiceCardWorkflowDefinitionStarterCodes.SERVICE_OWNER, operatingUserAccountId))
        {
            userRole = ServiceCardWorkflowDefinitionStarterCodes.SERVICE_OWNER;
        }
        else
        {
            throw new InvalidOperationException("User does not have required role to start workflow");
        }
        List<WorkflowMappingConfig> WorkflowMappings = new()
        {
            new() { BusinessType = BusinesTypeCodes.SERVICE_CATALOGUE, ActionType = ServiceActionType.AddNew, UserRole = ServiceCardWorkflowDefinitionStarterCodes.SERVICE_OWNER, WorkflowDefinitionCode = WorkflowDefinitionCode.NEW_SERVICE_OWNER },
            new() { BusinessType = BusinesTypeCodes.SERVICE_CATALOGUE, ActionType = ServiceActionType.AddNew, UserRole = ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, WorkflowDefinitionCode = WorkflowDefinitionCode.NEW_SERVICE_PIONEER },
            new() { BusinessType = BusinesTypeCodes.SERVICE_CATALOGUE, ActionType = ServiceActionType.Modify, UserRole = ServiceCardWorkflowDefinitionStarterCodes.SERVICE_OWNER, WorkflowDefinitionCode = WorkflowDefinitionCode.MODIFY_SERVICE_OWNER },
            new() { BusinessType = BusinesTypeCodes.SERVICE_CATALOGUE, ActionType = ServiceActionType.Modify, UserRole = ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, WorkflowDefinitionCode = WorkflowDefinitionCode.MODIFY_SERVICE_PIONEER }
        };
        var mapping = WorkflowMappings.FirstOrDefault(m =>
                m.BusinessType == businessType &&
                m.ActionType == actionType &&
                m.UserRole == userRole);

        if (mapping == null)
        {
            throw new InvalidOperationException($"No workflow mapping found for BusinessType: {businessType}, ActionType: {actionType}, UserRole: {userRole}");
        }

        return mapping.WorkflowDefinitionCode;
    }


    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        var serviceCatalogueItem = (ServiceCatalogueItem)entity;
        List<BusinessValidationResult> businessValidationResults = base.ValidateBeforeSave(entity, operatingUserAccountId);

        BusinessValidationResult? checkNameValidationResult = this.ValidateServiceCatalogueItemName(serviceCatalogueItem, operatingUserAccountId);
        if (checkNameValidationResult != null)
            businessValidationResults.Add(checkNameValidationResult);

        BusinessValidationResult? checkServiceIsValidForModificationValidationResult = this.ValidateServiceIsValidForModification(serviceCatalogueItem, operatingUserAccountId);
        if (checkServiceIsValidForModificationValidationResult != null)
            businessValidationResults.Add(checkServiceIsValidForModificationValidationResult);

        return businessValidationResults;
    }

    public List<BaseEntity> GetServiceCatalogueItemsList(ServiceCatalogueItemsListAdvanceSearchCriteria serviceCatalogueItemsListSearchCriteria, out int totalRecordsCount, int operatingUserAccountId)
    {
        ServiceCatalogueItemDataAccess entityDataAccess = new ServiceCatalogueItemDataAccess(Context);

        return entityDataAccess.GetServiceCatalogueItemsList(serviceCatalogueItemsListSearchCriteria, out totalRecordsCount, operatingUserAccountId);
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        object operationType = GetAdditionalData("OperationType", additionalData);
        if (operationType != null)
        {
            if (operationType == "Save")
            {

                ServiceCatalogueItem newEntity = new ServiceCatalogueItem();

                newEntity.ServiceCode = GenerateServiceCode();


                return newEntity;
            }
            if (operationType == "Modify")
            {
                object oldVersionId = GetAdditionalData("OldVersionId", additionalData);
                var serviceCatalogueItem = this.Get(Convert.ToInt32(oldVersionId), operatingUserAccountId) as ServiceCatalogueItem;
                if (serviceCatalogueItem.ActivationDate == null)
                {
                    serviceCatalogueItem.BusinessValidationResults.Add(new BusinessValidationResult
                    {
                        ValidationType = ValidationResultType.Error,
                        ValidationCode = "ERROR_SERVICE_NOT_VALID_FOR_MODIFICATION_NOT_LAST_VERSION",
                        LocalizedNeeded = true,
                        ValidationText = "يوجد طلب فعال للخدمة / لا يمكن بدء طلب جديد"
                    });
                }
                ServiceCatalogueItem newEntity = serviceCatalogueItem;

                return newEntity;
            }
            else if (operationType == "Fetch")
            {

                VW_SERVICE_CATALOGUE_ITEM newEntity = new VW_SERVICE_CATALOGUE_ITEM();

                newEntity.ServiceCode = GenerateServiceCode();


                return newEntity;
            }
        }
        return null;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == ObjectsContants.SERVICE_CATALOGUE_LIST)
        {
            BaseEntityList serviceCatalogueItemList = new BaseEntityList();

            serviceCatalogueItemList.List = new List<BaseEntity>();

            return serviceCatalogueItemList;
        }
        else
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            ServiceCatalogueItem dbEntity = Get(parsedId, operatingUserAccountId) as ServiceCatalogueItem;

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

    public BaseEntity Decommission(BaseEntity entity, int operatingUserAccountId)
    {
        var service = entity as ServiceCatalogueItem;
        service.IsActive = false;
        service.ModifiedByUserAccountID = operatingUserAccountId;
        service.ModificationDate = DateTime.Now;
        return service;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        ServiceCatalogueItem serviceCatalogueItem = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            serviceCatalogueItem = this.Get(int.Parse(objectId), operatingUserAccountId) as ServiceCatalogueItem;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            if (formContent.AdditionalData != null)
            {
                additionalData.Add("OperationType", "Modify");
                additionalData.Add("OldVersionId", formContent.AdditionalData);
                serviceCatalogueItem = InitializeNewEntity(operatingUserAccountId, additionalData) as ServiceCatalogueItem;
                serviceCatalogueItem.ServiceCatalogueItemID = 0;
                serviceCatalogueItem.Version = 0;
                serviceCatalogueItem.ActivationDate = null;
                serviceCatalogueItem.IsActive = false;
                return serviceCatalogueItem;
            }
            else
                additionalData.Add("OperationType", "Save");

            serviceCatalogueItem = InitializeNewEntity(operatingUserAccountId, additionalData) as ServiceCatalogueItem;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            serviceCatalogueItem.ServiceCatalogueItemID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(serviceCatalogueItem, formContent, formCode, objectId, operatingUserAccountId);

        return serviceCatalogueItem;
    }


    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }

    private string GenerateServiceCode()
    {
        var latestItem = Context.ServiceCatalogueItems
            .OrderByDescending(x => x.ServiceCatalogueItemID)
            .FirstOrDefault();

        int nextId = latestItem != null ? latestItem.ServiceCatalogueItemID + 1 : 1;

        return $"DLD-{DateTime.Now.Year}-{nextId:D4}";
    }

    public List<LookupContainer> GetAllServices()
    {
        List<LookupContainer> lookupContainers = new List<LookupContainer>();

        var baseEntities = this.Context.ServiceCatalogueItems
            .Where(l => l.IsActive == true)
            .AsNoTracking().Select(x => new
            {
                x.ServiceNameArabic,
                x.ServiceCatalogueItemID,
                x.ServiceCode,
                x.ServiceNameEnglish
                // Only scalar properties — navigation properties are ignored
            })
            .ToList();
        foreach (var entity in baseEntities)
        {
            lookupContainers.Add(new LookupContainer
            {
                Text = entity.ServiceNameArabic,
                TextEnglish = entity.ServiceNameEnglish,
                Value = entity.ServiceCatalogueItemID.ToString(),
                Code = entity.ServiceCode.ToString()
            });
        }
        return lookupContainers;
    }

    public ServiceCatalogueItem? UpdateVersion(ServiceCatalogueItem serviceCatalogueItem, int operatingUserId)
    {
        ServiceCatalogueItemDataAccess serviceCatalogueItemDataAccess = new ServiceCatalogueItemDataAccess(Context);
        var oldVersion = serviceCatalogueItemDataAccess.GetOldVersion(serviceCatalogueItem, operatingUserId) as ServiceCatalogueItem;
        if (oldVersion != null)
        {
            oldVersion.IsActive = false;
            this.ValidateAndPerformSave(oldVersion, operatingUserId);
        }
        int lastVersion = serviceCatalogueItemDataAccess.GetServiceCatalogueItemLastVersion(serviceCatalogueItem.ServiceCode, operatingUserId);
        serviceCatalogueItem.Version = lastVersion + 1;
        serviceCatalogueItem.IsActive = true;
        serviceCatalogueItem.ActivationDate = DateTime.Now;
        this.ValidateAndPerformSave(serviceCatalogueItem, operatingUserId);
        if (oldVersion!= null )
        {
            serviceCatalogueItemDataAccess.UpdateRelatedServiceIDToModifiedServiceId(oldVersion.ServiceCatalogueItemID, serviceCatalogueItem.ServiceCatalogueItemID);

        }
        return serviceCatalogueItem;
    }

    public void DeleteAllServiceDetailData(int serviceCatalogueItemId, string lookupComponenetName, int operatingUserAccountId)
    {
        switch (lookupComponenetName)
        {
            case "SERVICE_INTERNAL_RELATIONS":
                var serviceRelationBusinessLogic = new ServiceRelationBusinessLogic(Context, BusinessValidationResults);
                serviceRelationBusinessLogic.DeleteAllByServiceItemID(serviceCatalogueItemId, operatingUserAccountId);
                break;
            case "SUPPORTING_DOCUMENTS":
                var serviceSupportingDocumnetsBusinessLogic = new BusinessEntityDocumentBusinessLogic(Context, BusinessValidationResults);
                serviceSupportingDocumnetsBusinessLogic.DeleteAllByBusinessTypeID(serviceCatalogueItemId,BusinesTypeCodes.SERVICE_CATALOGUE , operatingUserAccountId);
                break;
            default:
                var serviceDetailBusinessLogic = new ServiceDetailBusinessLogic(Context, BusinessValidationResults);
                serviceDetailBusinessLogic.DeleteAllByServiceItemIDAndDetailCode(serviceCatalogueItemId, lookupComponenetName, operatingUserAccountId);
                break;
        }
    }

    public ServiceCatalogueItem ToggleServiceItemDetailDataEntry(ServiceCatalogueItem serviceCatalogueItem, string lookupComponenetName, bool excludeFromCard)
    {
        switch (lookupComponenetName)
        {
            case "SERVICE_RELATIONS":
                serviceCatalogueItem.ExcludeRelations = excludeFromCard;
                break;

            case "SERVICE_INTERNAL_RELATIONS":
                serviceCatalogueItem.ExcludeInternalRelations = excludeFromCard;
                break;

            case "SERVICE_PARTNERS":
                serviceCatalogueItem.ExcludePartners = excludeFromCard;
                break;

            case "SERVICE_BENEFICIARIES":
                serviceCatalogueItem.ExcludeBeneficiaries = excludeFromCard;
                break;

            case "SERVICE_PROCEDURES":
                serviceCatalogueItem.ExcludeProcedures = excludeFromCard;
                break;

            case "SERVICE_FEES":
                serviceCatalogueItem.ExcludeFees = excludeFromCard;
                break;

            case "SERVICE_PAYMONT_METHODS":
                serviceCatalogueItem.ExcludePaymentMethods = excludeFromCard;
                break;

            case "SERVICE_DELIVIRY_CHANNELS":
                serviceCatalogueItem.ExcludeDeliveryChannels = excludeFromCard;
                break;

            case "SERVICE_OUTPUTS":
                serviceCatalogueItem.ExcludeOutputs = excludeFromCard;
                break;

            case "SERVICE_REQUIREMENTS_INDIVIDUALS":
                serviceCatalogueItem.ExcludeIndividualRequirments = excludeFromCard;
                break;

            case "SERVICE_REQUIREMENTS_COMPANIES":
                serviceCatalogueItem.ExcludeCompanyRequirments = excludeFromCard;
                break;

            case "SERVICE_TEMRMS_CONDITIONS":
                serviceCatalogueItem.ExcludeTermsAndConditions = excludeFromCard;
                break;

            case "SUPPORTING_DOCUMENTS":
                serviceCatalogueItem.ExcludeSupportedDocuments = excludeFromCard;
                break;
        }

        return serviceCatalogueItem;
    }

    public bool GetServiceCatlogueItemDetailExclusionStatus(int serviceCatalogueItemId, string lookupComponenetName)
    {
        ServiceCatalogueItemDataAccess serviceCatalogueItemDataAccess = new ServiceCatalogueItemDataAccess(Context);

        var serviceCatalogueItem = (serviceCatalogueItemDataAccess.GetFullBasicDetails(serviceCatalogueItemId, -1) as VW_SERVICE_CATALOGUE_ITEM)!;


        switch (lookupComponenetName)
        {
            case "SERVICE_RELATIONS":
                return serviceCatalogueItem.ExcludeRelations;

            case "SERVICE_INTERNAL_RELATIONS":
                return serviceCatalogueItem.ExcludeInternalRelations;

            case "SERVICE_PARTNERS":
                return serviceCatalogueItem.ExcludePartners;

            case "SERVICE_BENEFICIARIES":
                return serviceCatalogueItem.ExcludeBeneficiaries;

            case "SERVICE_PROCEDURES":
                return serviceCatalogueItem.ExcludeProcedures;

            case "SERVICE_FEES":
                return serviceCatalogueItem.ExcludeFees;

            case "SERVICE_PAYMONT_METHODS":
                return serviceCatalogueItem.ExcludePaymentMethods;

            case "SERVICE_DELIVIRY_CHANNELS":
                return serviceCatalogueItem.ExcludeDeliveryChannels;

            case "SERVICE_OUTPUTS":
                return serviceCatalogueItem.ExcludeOutputs;

            case "SERVICE_REQUIREMENTS_INDIVIDUALS":
                return serviceCatalogueItem.ExcludeIndividualRequirments;

            case "SERVICE_REQUIREMENTS_COMPANIES":
                return serviceCatalogueItem.ExcludeCompanyRequirments;

            case "SERVICE_TEMRMS_CONDITIONS":
                return serviceCatalogueItem.ExcludeTermsAndConditions;

            case "SUPPORTING_DOCUMENTS":
                return serviceCatalogueItem.ExcludeSupportedDocuments;
            default:
                return false;
        }
    }


    #region Validation
    private BusinessValidationResult? ValidateServiceCatalogueItemName(BaseEntity entity, int operatingUserAccountId)
    {
        ServiceCatalogueItemDataAccess serviceCatalogueItemDataAccess = new ServiceCatalogueItemDataAccess(Context);
        var serviceItem = (ServiceCatalogueItem)entity;

        if (entity.GetIdentity() == 0)
        {
            if (serviceCatalogueItemDataAccess.CheckServiceCatalogueItemNameExist(serviceItem.ServiceNameArabic, serviceItem.ServiceNameEnglish, null, serviceItem.ServiceCode))
            {
                return new BusinessValidationResult
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_SERVICE_WITH_SAME_NAME",
                    LocalizedNeeded = true,
                    ValidationText = "يوجد خدمة/ طلب بهذا الاسم يرجى اختيار اسم اخر"
                };
            }
        }
        else
        {
            var existingItem = serviceCatalogueItemDataAccess.GetAsNoTracking(serviceItem.ServiceCatalogueItemID, operatingUserAccountId) as ServiceCatalogueItem;

            bool isArabicChanged = !string.Equals(existingItem?.ServiceNameArabic, serviceItem.ServiceNameArabic, StringComparison.OrdinalIgnoreCase);
            bool isEnglishChanged = !string.Equals(existingItem?.ServiceNameEnglish, serviceItem.ServiceNameEnglish, StringComparison.OrdinalIgnoreCase);

            if (isArabicChanged || isEnglishChanged)
            {
                if (serviceCatalogueItemDataAccess.CheckServiceCatalogueItemNameExist(serviceItem.ServiceNameArabic, serviceItem.ServiceNameEnglish, serviceItem.ServiceCatalogueItemID, serviceItem.ServiceCode))
                {
                    return new BusinessValidationResult
                    {
                        ValidationType = ValidationResultType.Error,
                        ValidationCode = "ERROR_SERVICE_WITH_SAME_NAME",
                        LocalizedNeeded = true,
                        ValidationText = "يوجد خدمة/ طلب بهذا الاسم يرجى اختيار اسم اخر"
                    };
                }
            }
        }

        return null;
    }


    private BusinessValidationResult? ValidateServiceIsValidForModification(BaseEntity entity, int operatingUserAccountId)
    {
        ServiceCatalogueItemDataAccess serviceCatalogueItemDataAccess = new ServiceCatalogueItemDataAccess(Context);
        var serviceItem = (ServiceCatalogueItem)entity;

        if (entity.GetIdentity() == 0)
        {
            if (serviceCatalogueItemDataAccess.HasActiveWorkflowInstanceByServiceCode(serviceItem.ServiceCode))
            {
                return new BusinessValidationResult
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_SERVICE_NOT_VALID_FOR_MODIFICATION",
                    LocalizedNeeded = true,
                    ValidationText = "يوجد طلب فعال للخدمة / لا يمكن بدء طلب جديد"
                };
            }
        }

        return null;
    }

    public List<BusinessValidationResult>? ValidateServiceCatalogueDetailsData(ServiceCatalogueItem entity, int operatingUserAccountId)
    {
        var businessValidationResluts = new List<BusinessValidationResult>();
        var catalogueItemId = entity.GetIdentity();

        var businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                                entity.ExcludeRelations,
                                                                                "SERVICE_RELATIONS",
                                                                                operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                                entity.ExcludeInternalRelations,
                                                                                "SERVICE_INTERNAL_RELATIONS",
                                                                                operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);



        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludePartners,
                                                                            "SERVICE_PARTNERS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeBeneficiaries,
                                                                            "SERVICE_BENEFICIARIES",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeProcedures,
                                                                            "SERVICE_PROCEDURES",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeFees,
                                                                            "SERVICE_FEES",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludePaymentMethods,
                                                                            "SERVICE_PAYMONT_METHODS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeDeliveryChannels,
                                                                            "SERVICE_DELIVIRY_CHANNELS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeOutputs,
                                                                            "SERVICE_OUTPUTS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeIndividualRequirments,
                                                                            "SERVICE_REQUIREMENTS_INDIVIDUALS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeCompanyRequirments,
                                                                            "SERVICE_REQUIREMENTS_COMPANIES",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeTermsAndConditions,
                                                                            "SERVICE_TEMRMS_CONDITIONS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);

        businessValidationReslut = CheckServiceItemDetailSectionDataEntry(catalogueItemId,
                                                                            entity.ExcludeSupportedDocuments,
                                                                            "SUPPORTING_DOCUMENTS",
                                                                            operatingUserAccountId);
        if (businessValidationReslut != null)
            businessValidationResluts.Add(businessValidationReslut);



        return businessValidationResluts;
    }

    public BusinessValidationResult? CheckServiceItemDetailSectionDataEntry(int serviceCatalogueItemId,
        bool serviceDetailExcluded,
        string componentLookupName,
        int operatingUserAccountId,
        bool checkInludedInCardCase = true)
    {
        var detalisListCount = 0;

        switch (componentLookupName)
        {
            case "SERVICE_INTERNAL_RELATIONS":
                var serviceRelationBusinessLogic = new ServiceRelationBusinessLogic(Context, BusinessValidationResults);
                detalisListCount = serviceRelationBusinessLogic.GetAllByServiceItemID(serviceCatalogueItemId, operatingUserAccountId).Count;
                break;
            case "SUPPORTING_DOCUMENTS":
                var serviceSupportingDocumnetsBusinessLogic = new BusinessEntityDocumentBusinessLogic(Context, BusinessValidationResults);
                detalisListCount = serviceSupportingDocumnetsBusinessLogic.GetAllByBusinessTypeID(serviceCatalogueItemId, BusinesTypeCodes.SERVICE_CATALOGUE, operatingUserAccountId).Count;
                break;
            default:
                var serviceDetailBusinessLogic = new ServiceDetailBusinessLogic(Context, BusinessValidationResults);
                detalisListCount = serviceDetailBusinessLogic.GetAllByServiceItemIDAndDetailCode(serviceCatalogueItemId, componentLookupName, operatingUserAccountId).Count;
                break;
        }

        if (serviceDetailExcluded && detalisListCount > 0)
        {
            return new BusinessValidationResult()
            {

                ValidationType = ValidationResultType.Error,
                ValidationCode = "DATA_EXCLUDED_FROM_CARD",
                LocalizedNeeded = true,
                ValidationText = componentLookupName + " is excluded from card .. but you have entered data",
                ArabicDelimetersValues = new List<string> { componentLookupName },
                EnglishDelimetersValues = new List<string> { componentLookupName }
            };
        }

        if (checkInludedInCardCase)
        {
            if (!serviceDetailExcluded && detalisListCount == 0)
            {
                return new BusinessValidationResult()
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "DATA_EXCLUDED_FROM_CARD",
                    LocalizedNeeded = true,
                    ValidationText = componentLookupName + " is included in card .. but have not entered data",
                    ArabicDelimetersValues = new List<string> { componentLookupName },
                    EnglishDelimetersValues = new List<string> { componentLookupName }
                };
            }
        }

        return null;
    }

    #endregion

}
