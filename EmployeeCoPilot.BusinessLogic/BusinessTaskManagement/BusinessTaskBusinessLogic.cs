using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessTaskBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessTaskBusinessLogic() : base()
    {

    }

    public BusinessTaskBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        BusinessTaskDataAccess entityDataAccess = new BusinessTaskDataAccess(Context);

        return entityDataAccess.GetAll(operatingUserAccountId);
    }

    public List<BaseEntity> GetTasksForWorkspace(TaskListSearchCriteria taskListSearchCriteria, int operatingUserAccountId)
    {
        BusinessTaskDataAccess entityDataAccess = new BusinessTaskDataAccess(Context);

        return entityDataAccess.GetTasksForWorkspace(taskListSearchCriteria,operatingUserAccountId);
    }

    public TaskSummarySearchResult GetTasksSummary(TaskSummarySearchCriteria taskSummarySearchCriteria, int operatingUserAccountId)
    {
        BusinessTaskDataAccess entityDataAccess = new BusinessTaskDataAccess(Context);

        return entityDataAccess.GetTasksSummary(taskSummarySearchCriteria, operatingUserAccountId);
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessTaskDataAccess entityDataAccess = new BusinessTaskDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessTaskDataAccess entityDataAccess = new BusinessTaskDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as BusinessTask;

        return createdEntity;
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

            businessTaskList.List = this.GetTasksForWorkspace(new TaskListSearchCriteria(), operatingUserAccountId);

            return businessTaskList;
        }
        else
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            BusinessTask dbEntity = this.Get(parsedId, operatingUserAccountId) as BusinessTask;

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
        BusinessTask newEntity = new BusinessTask();

        newEntity.Title = string.Empty;
        newEntity.StartDate = DateTime.Now;

        newEntity.DueDate = DateTime.Now.AddDays(1);

        return newEntity;
    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        BusinessTask businessTask = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            businessTask = this.Get(int.Parse(objectId), operatingUserAccountId) as BusinessTask;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            businessTask = InitializeNewEntity(operatingUserAccountId, additionalData) as BusinessTask;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            businessTask.BusinessTaskID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(businessTask, formContent, formCode, objectId, operatingUserAccountId);

        return businessTask;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }
}
