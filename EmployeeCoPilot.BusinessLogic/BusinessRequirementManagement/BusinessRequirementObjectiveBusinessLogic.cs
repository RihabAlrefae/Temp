using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessRequirementObjectiveBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessRequirementObjectiveBusinessLogic() : base()
    {

    }

    public BusinessRequirementObjectiveBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public List<BaseEntity> GetAllByBusinessRequirementID(int businessRequirementId, int operatingUserAccountId)
    {
        BusinessRequirementObjectiveDataAccess entityDataAccess = new BusinessRequirementObjectiveDataAccess(Context);

        return entityDataAccess.GetAllByBusinessRequirementID(businessRequirementId, operatingUserAccountId);
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessRequirementObjectiveDataAccess entityDataAccess = new BusinessRequirementObjectiveDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessRequirementObjectiveDataAccess entityDataAccess = new BusinessRequirementObjectiveDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as BusinessRequirementObjective;

        return createdEntity;
    }
    protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessRequirementObjectiveDataAccess entityDataAccess = new BusinessRequirementObjectiveDataAccess(Context);

        var createdEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as BusinessRequirementObjective;

        return createdEntity;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new BusinessRequirementObjective();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        int.TryParse(formInitContainer.ObjectID, out int parsedId);

        BusinessRequirementObjective dbEntity = this.Get(parsedId, operatingUserAccountId) as BusinessRequirementObjective;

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
        BusinessRequirementObjective newEntity = new BusinessRequirementObjective();

        return newEntity;
    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        BusinessRequirementObjective  businessRequirementObjective = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            businessRequirementObjective = this.Get(int.Parse(objectId), operatingUserAccountId) as BusinessRequirementObjective;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            businessRequirementObjective = InitializeNewEntity(operatingUserAccountId, additionalData) as BusinessRequirementObjective;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            businessRequirementObjective.BusinessRequirementObjectiveID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(businessRequirementObjective, formContent, formCode, objectId, operatingUserAccountId);

        return businessRequirementObjective;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }
}
