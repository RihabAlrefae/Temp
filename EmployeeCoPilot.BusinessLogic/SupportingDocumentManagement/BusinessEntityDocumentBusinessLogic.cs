using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

namespace EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement
{
    public class BusinessEntityDocumentBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
    {

        public BusinessEntityDocumentBusinessLogic() : base()
        {

        }

        public BusinessEntityDocumentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults) { }

        public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessEntityDocument businessEntityDocument = null;

            if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
            {
                businessEntityDocument = this.Get(int.Parse(objectId), operatingUserAccountId) as BusinessEntityDocument;
            }
            else
            {
                Dictionary<string, object> additionalData = new Dictionary<string, object>();

                additionalData.Add("OperationType", "Save");
                businessEntityDocument = InitializeNewEntity(operatingUserAccountId, additionalData) as BusinessEntityDocument;
            }

            if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
            {
                businessEntityDocument.BusinessEntityDocumentID = int.Parse(objectId);
            }

            UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

            UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_ENTITY_DOCUMENT, this.Context, this.BusinessValidationResults);

            uibusinessLogicBaseClass.ConvertToModel(businessEntityDocument, formContent, formCode, objectId, operatingUserAccountId);

            return businessEntityDocument;

        }
        protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
        {
            BusinessEntityDocumentDataAccess serviceCatalogueItemDataAccess = new BusinessEntityDocumentDataAccess(Context);

            return serviceCatalogueItemDataAccess.Save(entity, operatingUserAccountId) as BusinessEntityDocument;

        }

        protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
        {
            BusinessEntityDocumentDataAccess entityDataAccess = new BusinessEntityDocumentDataAccess(Context);

            var deletedEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as BusinessEntityDocument;

            return deletedEntity;
        }

        public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
        {
            object operationType = GetAdditionalData("OperationType", additionalData);
            if (operationType != null)
            {
                if (operationType == "Save")
                {
                    BusinessEntityDocument businessEntityDocument = new BusinessEntityDocument();

                    return businessEntityDocument;
                }
                else if (operationType == "Fetch")
                {
                    VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS newEntity = new VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS();

                    return newEntity;
                }
            }
            return null;
        }
        public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            BusinessEntityDocument dbEntity = this.Get(parsedId, operatingUserAccountId) as BusinessEntityDocument;

            if (dbEntity == null)
            {
                return null;
            }
            else
            {
                return dbEntity;
            }

        }
        public override BaseEntity? Get(int id, int operatingUserAccountId)
        {
            BusinessEntityDocumentDataAccess entityDataAccess = new BusinessEntityDocumentDataAccess(Context);

            return entityDataAccess.Get(id, operatingUserAccountId);
        }

        public List<BaseEntity> GetAllByBusinessTypeID(int businessEntityID, string businessTypeCode, int operatingUserAccountId)
        {
            BusinessEntityDocumentDataAccess entityDataAccess = new BusinessEntityDocumentDataAccess(Context);

            return entityDataAccess.GetByBusinessEntityID(businessEntityID, businessTypeCode, operatingUserAccountId);
        }

        public List<BusinessEntityDocument> GetByBusinessEntityAndSupportingLookupID(int businessEntityID, int supportingDocLookupID, int operatingUserAccountId)
        {
            BusinessEntityDocumentDataAccess entityDataAccess = new BusinessEntityDocumentDataAccess(Context);

            return entityDataAccess.GetByBusinessEntityAndSupportingLookupID(businessEntityID, supportingDocLookupID, operatingUserAccountId);
        }

        public void DeleteAllByBusinessTypeID(int businessTypeId, string businessTypeCode, int operatingUserAccountId)
        {
            BusinessEntityDocumentDataAccess entityDataAccess = new BusinessEntityDocumentDataAccess(Context);

            entityDataAccess.DeleteByBusinessEntityID(businessTypeId, businessTypeCode, operatingUserAccountId);
        }

        public BaseEntity CreateBusinessEntity()
        {
            throw new NotImplementedException();
        }
    }
}
