using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessRequirementDomainBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessRequirementDomainBusinessLogic() : base()
    {

    }

    public BusinessRequirementDomainBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public List<BaseEntity> GetAllByBusinessRequirementID(int businessRequirementId, int operatingUserAccountId)
    {
        BusinessRequirementDomainDataAccess entityDataAccess = new BusinessRequirementDomainDataAccess(Context);

        return entityDataAccess.GetAllByBusinessRequirementID(businessRequirementId, operatingUserAccountId);
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessRequirementDomainDataAccess entityDataAccess = new BusinessRequirementDomainDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessRequirementDomainDataAccess entityDataAccess = new BusinessRequirementDomainDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as BusinessRequirementReason;

        return createdEntity;
    }
    protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessRequirementDomainDataAccess entityDataAccess = new BusinessRequirementDomainDataAccess(Context);

        var createdEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as BusinessTaskExtraField;

        return createdEntity;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new BusinessRequirementDomain();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        int.TryParse(formInitContainer.ObjectID, out int parsedId);

        BusinessRequirementDomain dbEntity = this.Get(parsedId, operatingUserAccountId) as BusinessRequirementDomain;

        if (dbEntity == null)
        {
            return null;
        }
        else
        {
            return dbEntity;
        }

    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        BusinessRequirementDomain newEntity = new BusinessRequirementDomain();

        return newEntity;
    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        BusinessRequirementDomain businessRequirementDomain = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            businessRequirementDomain = this.Get(int.Parse(objectId), operatingUserAccountId) as BusinessRequirementDomain;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            businessRequirementDomain = InitializeNewEntity(operatingUserAccountId, additionalData) as BusinessRequirementDomain;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            businessRequirementDomain.BusinessRequirementDomainID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(businessRequirementDomain, formContent, formCode, objectId, operatingUserAccountId);

        return businessRequirementDomain;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }
}
