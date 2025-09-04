using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;

public class ServiceDetailBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{

    private CacheService _cacheService { get; set; }

    public ServiceDetailBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public ServiceDetailBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public ServiceDetailBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }
    public ServiceDetailBusinessLogic() : base() { }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        ServiceDetailDataAccess entityDataAccess = new ServiceDetailDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        ServiceDetail newEntity = new ServiceDetail();
        return newEntity;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new ServiceDetail();
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public List<BaseEntity> GetAllByServiceItemIDAndDetailCode(int serviceItemId, string serviceCardDetailCode, int operatingUserAccountId)
    {
        ServiceDetailDataAccess entityDataAccess = new ServiceDetailDataAccess(Context);

        return entityDataAccess.GetAllByServiceItemIDAndDetailCode(serviceItemId, serviceCardDetailCode, operatingUserAccountId);
    }

    public List<BaseEntity> GetAllByServiceItemID(int serviceItemId, int operatingUserAccountId)
    {
        ServiceDetailDataAccess entityDataAccess = new ServiceDetailDataAccess(Context);

        return entityDataAccess.GetAllByServiceItemID(serviceItemId, operatingUserAccountId);
    }


    public void DeleteAllByServiceItemIDAndDetailCode(int serviceItemId, string serviceCardDetailCode, int operatingUserAccountId)
    {
        ServiceDetailDataAccess entityDataAccess = new ServiceDetailDataAccess(Context);

        entityDataAccess.DeleteAllByServiceItemIDAndDetailCode(serviceItemId, serviceCardDetailCode, operatingUserAccountId);
    }



    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        ServiceDetailDataAccess entityDataAccess = new ServiceDetailDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ServiceDetail;

        // CompareServiceDetailWithPreviousVersion(createdEntity, operatingUserAccountId);

        return createdEntity;
    }

    protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        ServiceDetailDataAccess entityDataAccess = new ServiceDetailDataAccess(Context);

        var deletedEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as ServiceDetail;

        //LogServiceDetailDeletion(deletedEntity, operatingUserAccountId);

        return deletedEntity;
    }
    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        int.TryParse(formInitContainer.ObjectID, out int parsedId);

        ServiceDetail dbEntity = Get(parsedId, operatingUserAccountId) as ServiceDetail;

        if (dbEntity == null)
        {
            return null;
        }
        else
        {
            return dbEntity;
        }

    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        ServiceDetail serviceDetail = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            serviceDetail = Get(int.Parse(objectId), operatingUserAccountId) as ServiceDetail;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            serviceDetail = InitializeNewEntity(operatingUserAccountId, additionalData) as ServiceDetail;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            serviceDetail.ServiceDetailID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(serviceDetail, formContent, formCode, objectId, operatingUserAccountId);

        return serviceDetail;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        List<BusinessValidationResult> businessValidationResults = base.ValidateBeforeSave(entity, operatingUserAccountId);
        BusinessValidationResult? businessValidationResult = ValidateUniqueServiceDetail(entity, operatingUserAccountId);
        if (businessValidationResult != null)
            businessValidationResults.Add(businessValidationResult);
        return businessValidationResults;
    }

    #region Validation

    private BusinessValidationResult? ValidateUniqueServiceDetail(BaseEntity entity, int operatingUserAccountId)
    {
        var serviceDetailDataAccess = new ServiceDetailDataAccess(Context);
        var serviceDetail = entity as ServiceDetail;
        if (serviceDetail != null)
        {
            if (serviceDetailDataAccess.IsDuplicateServiceDetail(serviceDetail))
            {
                return new BusinessValidationResult
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "DUPLICATED_DETAILS",
                    LocalizedNeeded = true,
                    ValidationText = "A service detail with the same type already exists.!"
                };
            }
        }
        return null;
    }

    #endregion
}
