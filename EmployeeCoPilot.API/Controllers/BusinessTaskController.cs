using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class BusinessTaskController : BaseApiController 
{
    public BusinessTaskController(ApplicationUIManager applicationUIManager,
     UIContent uIContent,
     CacheService cacheService) : base(applicationUIManager, uIContent, cacheService)
    {
        
    }

    [HttpPost(Name = "GetPendingTasks")]
    public IActionResult GetPendingTasks(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(FormCode!, null, null) as BusinessTaskBusinessLogic)
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId) as ApplicationFormComponent;

            var pendingTasks = new BaseEntityList();

            var taskListSearchCriteria = new TaskListSearchCriteria();

            taskListSearchCriteria.OwnerUserAccountID = CurrentUserAccount.UserAccountID;

            if (uiRenderContainer.SearchCriterias != null)
            {
                if (uiRenderContainer.SearchCriterias.FirstOrDefault(c => c.Key == TaskSearchCriterias.SERACH_TEXT) != null)
                {
                    taskListSearchCriteria.SearchText = uiRenderContainer.SearchCriterias.FirstOrDefault(c => c.Key == TaskSearchCriterias.SERACH_TEXT).Value.ToString();
                }
                if (uiRenderContainer.SearchCriterias.FirstOrDefault(c => c.Key == TaskSearchCriterias.SHOW_COMPETED) != null)
                {
                    taskListSearchCriteria.ShowCompleted = bool.Parse(uiRenderContainer.SearchCriterias.FirstOrDefault(c => c.Key == TaskSearchCriterias.SHOW_COMPETED).Value.ToString());
                }
            }

            pendingTasks.List = businessEntityLogic.GetTasksForWorkspace(taskListSearchCriteria, CurrentUserAccount.UserAccountID);
           
            PopulateList(pendingTasks, _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), uiRenderContainer);
        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetPendingTasksSummary")]
    public IActionResult GetPendingTasksSummary(UIRenderContainer uiRenderContainer)
    {
        _uIContent = GetTasksSummary(TasksSummaryType.PENDING, uiRenderContainer);

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetInqueueTasksSummary")]
    public IActionResult GetInqueueTasksSummary(UIRenderContainer uiRenderContainer)
    {
        _uIContent = GetTasksSummary(TasksSummaryType.IN_QUEUE, uiRenderContainer);

        return Ok(_uIContent);
    }


    [HttpPost(Name = "GetCompletedTasksSummary")]
    public IActionResult GetCompletedTasksSummary(UIRenderContainer uiRenderContainer)
    {
        _uIContent = GetTasksSummary(TasksSummaryType.COMPLETED, uiRenderContainer);

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetLateTasksSummary")]
    public IActionResult GetLateTasksSummary(UIRenderContainer uiRenderContainer)
    {
        _uIContent = GetTasksSummary(TasksSummaryType.LATE, uiRenderContainer);

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetTask")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW, ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult GetTask(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(FormCode!, null, null) as BusinessTaskBusinessLogic)
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            BusinessTask businessTask = businessEntityLogic.Get(ObjectId, _applicationUIManager.CurrentUserAccount.UserAccountID) as BusinessTask;

            if (businessTask == null)
            {
                businessTask = businessEntityLogic.InitializeNewEntity(_applicationUIManager.CurrentUserAccount.UserAccountID, null) as BusinessTask;
            }

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.GetDecodedFormCode(uiRenderContainer.FormEncoder), businessTask);
        }
        
        return Ok(_uIContent);
    }


    [HttpPost(Name = "Save")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult Save(FormContent formContent)
    {
        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(FormCode!, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }
           
            //Convert to Recap Model.
            BusinessTask baseEntity =
                (businessEntityLogic.ConvertToModel(formContent, FormCode!, ObjectId!.ToString()!, CurrentUserAccount.UserAccountID) as BusinessTask)!;

            //Do Business.
            baseEntity.OwnerUserAccountID = _applicationUIManager.CurrentUserAccount.UserAccountID;
            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);


            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                    businessEntityLogic,
                    appForm,
                    baseEntity,
                    formContent.SuccessCallbackFunction!);
            
            return Ok(_uIContent);
        } 
    }

    private UIContent GetTasksSummary(string tasksSummaryType, UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(FormCode!, null, null) as BusinessTaskBusinessLogic)
        {
            var applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            var applicationFormComponent = applicationFormComponentBusinessLogic.Get(uiRenderContainer.ApplicationFormComponentId, _applicationUIManager.CurrentUserAccount.UserAccountID) as ApplicationFormComponent;

            var taskSummarySearchCriteria = new TaskSummarySearchCriteria();

            taskSummarySearchCriteria.OwnerUserAccountID = _applicationUIManager.CurrentUserAccount.UserAccountID;

            taskSummarySearchCriteria.TasksSummaryType = tasksSummaryType;

            TaskSummarySearchResult taskSummarySearchResult = businessEntityLogic.GetTasksSummary(taskSummarySearchCriteria, _applicationUIManager.CurrentUserAccount.UserAccountID);

            taskSummarySearchResult.GroupingType = _applicationUIManager.GetLabelValue("BusinessTasksResources", tasksSummaryType);

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), FormCode, taskSummarySearchResult);
        }
        return _uIContent;
    }

    [HttpPost(Name = "GetTaskExtraFields")]
    public IActionResult GetTaskExtraFields(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();
        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.BUSINESS_TASK_EXTRA_FIELD, null, null) as BusinessTaskExtraFieldBusinessLogic)
        {
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divTaskExtraFields");

            BaseEntityList businessTaskExtraFields = new BaseEntityList();

            businessTaskExtraFields.List = businessEntityLogic.GetByBusinessTask(ObjectId, _applicationUIManager.CurrentUserAccount.UserAccountID);

            PopulateList(businessTaskExtraFields, _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), uiRenderContainer);
        }
        return Ok(_uIContent);
    }

    [HttpPost(Name = "SaveExtraField")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveExtraField(FormContent formContent)
    {
        string extraFieldId = _applicationUIManager.DecryptString(formContent.ObjectId);

        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EXTRA_FIELD, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                 formContent.FormEncoder,
                 formContent.SuccessCallbackFunction!,
                 extraFieldId);

                return Ok(_uIContent);
            }
            //Convert to Recap Model.
            BaseEntity baseEntity =
                businessEntityLogic.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EXTRA_FIELD, extraFieldId, CurrentUserAccount.UserAccountID);

            //Do Business.
            if (baseEntity.IsNew)
            {
                ((BusinessTaskExtraField)baseEntity).BusinessTaskID = ObjectId;
            }

            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    baseEntity,
                    formContent.SuccessCallbackFunction!);
            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "CompleteTask")]
    public IActionResult CompleteTask(FormContent formContent)
    {
        
        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EDIT, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {

                PrepareUIContentAfterFailure(businessEntityLogic,
                formContent.FormEncoder,
                formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }
            //Convert to Recap Model.
            BusinessTask baseEntity =
                businessEntityLogic.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EDIT, ObjectId.ToString(), CurrentUserAccount.UserAccountID) as BusinessTask;

            //Do Business.
            baseEntity.CompletedDate = DateTime.Now;

            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);


            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                businessEntityLogic,
                appForm,
                baseEntity,
                formContent.SuccessCallbackFunction!);
            _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

            return Ok(_uIContent);
        }

       

    }

    [HttpPost(Name = "TurnOnTask")]
    public IActionResult TurnOnTask(FormContent formContent)
    {
        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EDIT, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {

                PrepareUIContentAfterFailure(businessEntityLogic,
                formContent.FormEncoder,
                formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }
            //Convert to Recap Model.
            BusinessTask baseEntity =
                businessEntityLogic.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EDIT, ObjectId.ToString(), CurrentUserAccount.UserAccountID) as BusinessTask;

            //Do Business.
            baseEntity.CompletedDate = null;

            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);


            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                businessEntityLogic,
                appForm,
                baseEntity,
                formContent.SuccessCallbackFunction!);
            _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

            return Ok(_uIContent);
        }


    }

    [HttpPost(Name = "DeleteExtraField")]
    public IActionResult DeleteExtraField(FormContent formContent)
    {
        string extraFieldId = _applicationUIManager.DecryptString(formContent.ObjectId);

        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EXTRA_FIELD, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            BusinessTaskExtraField baseEntity = businessEntityLogic.Get(int.Parse(extraFieldId), _applicationUIManager.CurrentUserAccount.UserAccountID) as BusinessTaskExtraField;

            if (baseEntity != null)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                 formContent.FormEncoder,
                 formContent.SuccessCallbackFunction!,
                 extraFieldId);

                return Ok(_uIContent);
            }


            baseEntity.BusinessValidationResults = businessEntityLogic.Delete(baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);
            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                businessEntityLogic,
                appForm,
                baseEntity,
                formContent.SuccessCallbackFunction!);
            _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

            return Ok(_uIContent);

        }
    }
}
