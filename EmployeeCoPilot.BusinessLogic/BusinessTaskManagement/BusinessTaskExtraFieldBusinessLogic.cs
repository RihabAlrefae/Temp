using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessTaskExtraFieldBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessTaskExtraFieldBusinessLogic() : base()
    {

    }

    public BusinessTaskExtraFieldBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public List<BaseEntity> GetByBusinessTask(int businessTaskId, int operatingUserAccountId)
    {
        BusinessTaskExtraFieldDataAccess entityDataAccess = new BusinessTaskExtraFieldDataAccess(Context);

        return entityDataAccess.GetByBusinessTask(businessTaskId, operatingUserAccountId);
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessTaskExtraFieldDataAccess entityDataAccess = new BusinessTaskExtraFieldDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessTaskExtraFieldDataAccess entityDataAccess = new BusinessTaskExtraFieldDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as BusinessTaskExtraField;

        return createdEntity;
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        BusinessTaskExtraField businessTaskExtraField = new BusinessTaskExtraField();

        return businessTaskExtraField;
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        BusinessTaskExtraField businessTaskExtraField = new BusinessTaskExtraField();

        return businessTaskExtraField;
    }

    protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessTaskExtraFieldDataAccess entityDataAccess = new BusinessTaskExtraFieldDataAccess(Context);

        var createdEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as BusinessTaskExtraField;

        return createdEntity;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new BusinessTaskExtraField();
    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        BusinessTaskExtraField businessTaskExtraField = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            businessTaskExtraField = this.Get(int.Parse(objectId), operatingUserAccountId) as BusinessTaskExtraField;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            
            businessTaskExtraField = InitializeNewEntity(operatingUserAccountId, additionalData) as BusinessTaskExtraField;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            businessTaskExtraField.BusinessTaskExtraFieldID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(businessTaskExtraField, formContent, formCode, objectId, operatingUserAccountId);

        return businessTaskExtraField;
    }
}
