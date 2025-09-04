using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement
{
   public class ServiceRelationBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
    {
        public ServiceRelationBusinessLogic():base()
        {
                
        }
        public ServiceRelationBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
        {

        }
        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            ServiceRelationDataAccess entityDataAccess = new ServiceRelationDataAccess(Context);

            return entityDataAccess.Get(id, operatingUserAccountId);
        }

        public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
        {
            ServiceRelation newEntity = new ServiceRelation();
            return newEntity;
        }

        public List<BaseEntity> GetAllByServiceItemID(int serviceItemID, int operatingUserAccountId)
        {
            ServiceRelationDataAccess entityDataAccess = new ServiceRelationDataAccess(Context);

            return entityDataAccess.GetAllByServiceItemID(serviceItemID, operatingUserAccountId);
        }

        public void DeleteAllByServiceItemID(int serviceItemID, int operatingUserAccountId)
        {
            ServiceRelationDataAccess entityDataAccess = new ServiceRelationDataAccess(Context);

            entityDataAccess.DeleteAllByServiceItemID(serviceItemID, operatingUserAccountId);
        }



        public BaseEntity CreateBusinessEntity()
        {
            return new ServiceRelation();
        }

        protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
        {
            ServiceRelationDataAccess entityDataAccess = new ServiceRelationDataAccess(Context);

            var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ServiceRelation;

            return createdEntity;
        }

        protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
        {
            ServiceRelationDataAccess entityDataAccess = new ServiceRelationDataAccess(Context);

            var createdEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as ServiceRelation;

            return createdEntity;
        }

        public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            ServiceRelation dbEntity = Get(parsedId, operatingUserAccountId) as ServiceRelation;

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

        public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
        {
            List<BusinessValidationResult> businessValidationResults = base.ValidateBeforeSave(entity, operatingUserAccountId);
            BusinessValidationResult? businessValidationResult = ValidateUniqueServiceRelation(entity, operatingUserAccountId);
            if (businessValidationResult != null)
                businessValidationResults.Add(businessValidationResult);
            return businessValidationResults;
        }

        #region Validation

        private BusinessValidationResult? ValidateUniqueServiceRelation(BaseEntity entity, int operatingUserAccountId)
        {
            var serviceRelationDataAccess = new ServiceRelationDataAccess(Context);
            var serviceRelation = entity as ServiceRelation;
            if (serviceRelation != null)
            {
                if (serviceRelationDataAccess.IsDuplicateServiceDetail(serviceRelation))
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

        public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            ServiceRelation serviceRelation = null;

            if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
            {
                serviceRelation = Get(int.Parse(objectId), operatingUserAccountId) as ServiceRelation;
            }
            else
            {
                Dictionary<string, object> additionalData = new Dictionary<string, object>();
                serviceRelation = InitializeNewEntity(operatingUserAccountId, additionalData) as ServiceRelation;
            }

            if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
            {
                serviceRelation.ServiceRelationID = int.Parse(objectId);
            }

            UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

            UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION, Context, BusinessValidationResults);

            uibusinessLogicBaseClass.ConvertToModel(serviceRelation, formContent, formCode, objectId, operatingUserAccountId);

            return serviceRelation;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

            UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

            formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

            return formHTML;
        }
    }
}
