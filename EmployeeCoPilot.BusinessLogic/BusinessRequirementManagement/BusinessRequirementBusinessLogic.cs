using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.ComponentModel;

public class BusinessRequirementBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessRequirementBusinessLogic() : base()
    {

    }

    public BusinessRequirementBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessRequirementDataAccess entityDataAccess = new BusinessRequirementDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public BaseEntity GetFullBasicDetails(int id, int operatingUserAccountId)
    {
        BusinessRequirementDataAccess entityDataAccess = new BusinessRequirementDataAccess(Context);

        return entityDataAccess.GetFullBasicDetails(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessRequirementDataAccess entityDataAccess = new BusinessRequirementDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as BusinessRequirement;

        return createdEntity;
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        List<BusinessValidationResult> businessValidationResults = base.ValidateBeforeSave(entity, operatingUserAccountId);


        return businessValidationResults;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new UserAccount();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == CacheServiceHelper.ObjectsContants.BUSINESS_TASKS_LIST)
        {
            BaseEntityList businessTaskList = new BaseEntityList();

            //businessTaskList.List = this.GetTasksForWorkspace(new TaskListSearchCriteria(), operatingUserAccountId);

            return businessTaskList;
        }
        else
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            BusinessRequirement dbEntity = this.Get(parsedId, operatingUserAccountId) as BusinessRequirement;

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
    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        object operationType = GetAdditionalData("OperationType", additionalData);
        if (operationType != null)
        {
            if (operationType == "Save")
            {
                BusinessRequirement businessRequirement = new BusinessRequirement();

                businessRequirement.Title = string.Empty;

                return businessRequirement;
            }
            else if (operationType == "Fetch")
            {
                VW_BUSINESS_REQUIREMENT_BASIC_DETAILS newEntity = new VW_BUSINESS_REQUIREMENT_BASIC_DETAILS();

                newEntity.Title = string.Empty;

                return newEntity;
            }
        }
        return null;
    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        BusinessRequirement businessRequirement = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            businessRequirement = this.Get(int.Parse(objectId), operatingUserAccountId) as BusinessRequirement;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            additionalData.Add("OperationType", "Save");
            businessRequirement = InitializeNewEntity(operatingUserAccountId, additionalData) as BusinessRequirement;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            businessRequirement.BusinessRequirementID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(businessRequirement, formContent, formCode, objectId, operatingUserAccountId);

        return businessRequirement;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }
}
