using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class WorkflowController: BaseApiController 
    {
        private const string requestTrailComponentId = "divRequestTrail";
        private const string requestStatusWizardComponentId = "divRequestStatusWizard";
        public WorkflowController(ApplicationUIManager applicationUIManager,
             UIContent uIContent,
             CacheService cacheService) : base(applicationUIManager,uIContent,cacheService)
        {
                
        }

        [HttpPost(Name = "StartWorkflow")]
        public IActionResult StartWorkflow(StartWorkflowContainer startWorkflowContainer, string businessTypeCode, int businessEntityId, int userId)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var instanceId = workflowEngine.StartWorkflowByCode(startWorkflowContainer, _applicationUIManager.CurrentUserAccount.UserAccountID);
                return Ok(new { InstanceId = instanceId });
            }

        }
        [HttpPost(Name = "MoveForward")]
        public IActionResult MoveForward(MoveForwardWorkflowContainer moveForwardWorkflowContainer)
        {
            try
            {
                using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
                {
                    WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                    var workflowInstance = workflowEngine.MoveForward(moveForwardWorkflowContainer, _applicationUIManager.CurrentUserAccount.UserAccountID);

                    if (workflowInstance == null)
                        return BadRequest("Invalid transition or workflow not found.");

                    return Ok(new
                    {
                        Message = "Step advanced",
                        WorkflowInstanceId = workflowInstance.WorkflowInstanceID,
                        WorkflowStatus = workflowInstance.WorkflowStatusID,
                        CompletedDate = workflowInstance.CompletedDate
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error.");
            }
        }

        [HttpPost(Name = "FinalApprove")]
        public IActionResult FinalApprove(int instanceID)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                workflowEngine.CompleteWorkflow(instanceID, _applicationUIManager.CurrentUserAccount.UserAccountID);
                return Ok("Workflow completed");
            }
        }

        [HttpPost(Name = "Cancel")]
        public IActionResult Cancel(int instanceID)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                workflowEngine.CancelWorkflow(instanceID, _applicationUIManager.CurrentUserAccount.UserAccountID);
                return Ok("Workflow canceled");
            }
        }

        [HttpPost(Name = "GetWorkflowInstanceTrail")]
        public IActionResult GetWorkflowInstanceTrail(UIRenderContainer uIRenderContainer)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {

                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                int businessRequirementId = _applicationUIManager.GetDecodedObjectId(uIRenderContainer.FormEncoder);

                BaseEntityList workflowInstanceSteps = new BaseEntityList();

                workflowInstanceSteps.List = workflowEngine.GetWorkflowInstanceTrail(businessRequirementId, _applicationUIManager.CurrentUserAccount.UserAccountID);

                _uIContent.SuccessCallbackFunction = uIRenderContainer.SuccessCallbackFunction;

                _uIContent.FormEncoder = uIRenderContainer.FormEncoder;

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(@"\WorkflowCommonComponents\WorkflowInstance_Trail.html"),
                    _applicationUIManager.DecodeFormEncode(uIRenderContainer.FormEncoder)[0],
                    workflowInstanceSteps);
                foreach (VW_SERVICE_CATALOGUE_REQUEST_TRAIL step in workflowInstanceSteps.List)
                {
                    BaseEntityList workflowInstanceStepComments = new BaseEntityList();
                    workflowInstanceStepComments.List = step.StepComments;
                    string html = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(@"\WorkflowCommonComponents\WorkflowInstanceStepComments_Trail.html"),
                    _applicationUIManager.DecodeFormEncode(uIRenderContainer.FormEncoder)[0],
                    workflowInstanceStepComments);
                    html = html.Replace("[STEP_ID]", step.WorkflowInstanceStepID.ToString());

                    _uIContent.HTML += html;
                }
                return Ok(_uIContent);
            }
        }

        [HttpPost(Name = "GetWorkflowInstanceStatusWizard")]
        public IActionResult GetWorkflowInstanceStatusWizard(UIRenderContainer uIRenderContainer)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                int businessRequirementId = _applicationUIManager.GetDecodedObjectId(uIRenderContainer.FormEncoder);

                BaseEntityList businessRequirementDomains = new BaseEntityList();

                businessRequirementDomains.List = workflowEngine.GetWorkflowInstanceStatusWizard(businessRequirementId, _applicationUIManager.CurrentUserAccount.UserAccountID);

                _uIContent.SuccessCallbackFunction = uIRenderContainer.SuccessCallbackFunction;

                _uIContent.FormEncoder = uIRenderContainer.FormEncoder;

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(@"\WorkflowCommonComponents\WorkflowInstance_StatusWizard.html"),
                    _applicationUIManager.DecodeFormEncode(uIRenderContainer.FormEncoder)[0],
                    businessRequirementDomains);

                return Ok(_uIContent);
            }
            
        }


        [HttpPost(Name = "GetWorkflowInstanceStepComments")]
        public IActionResult GetWorkflowInstanceStepComments(UIRenderContainer uIRenderContainer)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                int workflowInstanceId = _applicationUIManager.GetDecodedObjectId(uIRenderContainer.FormEncoder);

                BaseEntityList workflowInstanceStepsComments = new BaseEntityList();

                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetLastCompletedStepByInstanceId(ObjectId, _applicationUIManager.CurrentUserAccount.UserAccountID);
                if (workflowInstanceStep == null)
                {
                    return Ok(_uIContent);
                }
                workflowInstanceStepsComments.List = workflowEngine.GetWorkflowInstanceStepComments(workflowInstanceStep.WorkflowInstanceStepID, _applicationUIManager.CurrentUserAccount.UserAccountID);

                _uIContent.SuccessCallbackFunction = uIRenderContainer.SuccessCallbackFunction;

                _uIContent.FormEncoder = uIRenderContainer.FormEncoder;
               PopulateList(workflowInstanceStepsComments, _applicationUIManager.LoadHTML(@"\WorkflowCommonComponents\WorkflowInstanceStep_Comment_CheckList.html"), uIRenderContainer);
         

                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "GetWorkflowInstanceCurrentStepComments")]
        public IActionResult GetWorkflowInstanceCurrentStepComments(UIRenderContainer uIRenderContainer)
        {
            using (ApplicationFormComponentBusinessLogic businessEntityLogic = new ApplicationFormComponentBusinessLogic())
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                int workflowInstanceId = _applicationUIManager.GetDecodedObjectId(uIRenderContainer.FormEncoder);

                BaseEntityList workflowInstanceStepsComments = new BaseEntityList();

                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(ObjectId);
                if (workflowInstanceStep == null)
                {
                    return Ok(_uIContent);
                }
                workflowInstanceStepsComments.List = workflowEngine.GetWorkflowInstanceStepComments(workflowInstanceStep.WorkflowInstanceStepID, _applicationUIManager.CurrentUserAccount.UserAccountID);

                _uIContent.SuccessCallbackFunction = uIRenderContainer.SuccessCallbackFunction;

                _uIContent.FormEncoder = uIRenderContainer.FormEncoder;

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(@"\ServiceCatalogueRequests\ServiceCatalogueItemRequest_Comments_List.html"),
                    _applicationUIManager.DecodeFormEncode(uIRenderContainer.FormEncoder)[0],
                    workflowInstanceStepsComments);

                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "SaveComment")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult SaveComment(FormContent formContent)
        {
            string workflowInstanceStepCommentId = _applicationUIManager.DecryptString(formContent.ObjectId);

            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

            using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT, null, null) as BaseBusinessLogic)
            {
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(ObjectId);

                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                if (_uIContent.ControlsValidations.Count != 0)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                        formContent.FormEncoder,
                        formContent.SuccessCallbackFunction!,
                        workflowInstanceStepCommentId);

                    return Ok(_uIContent);
                }

                //Convert to Recap Model.
                BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                            ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT,
                                                                            workflowInstanceStepCommentId.ToString(),
                                                                            CurrentUserAccount.UserAccountID);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;
                //Do Business.
                if (baseEntity.IsNew)
                {
                    ((WorkflowInstanceStepComment)baseEntity).WorkflowInstanceStepID = workflowInstanceStep.WorkflowInstanceStepID;
                }

                baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction, businessEntityLogic, appForm, workflowInstance, formContent.SuccessCallbackFunction!);
                return Ok(_uIContent);

            }

        }

        [HttpPost(Name = "DeleteComment")]
        public IActionResult DeleteComment(FormContent formContent)
        {
            string workflowInstanceStepCommentId = _applicationUIManager.DecryptString(formContent.ObjectId);

            //Validate the data format.
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            //Initialize the business entity factor
            BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

            using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT, null, null) as BaseBusinessLogic)
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                WorkflowInstanceStepComment baseEntity = businessEntityLogic.Get(int.Parse(workflowInstanceStepCommentId), _applicationUIManager.CurrentUserAccount.UserAccountID) as WorkflowInstanceStepComment;

                if (baseEntity == null)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                     formContent.FormEncoder,
                     formContent.SuccessCallbackFunction!,
                     workflowInstanceStepCommentId);

                    return Ok(_uIContent);
                }


                baseEntity.BusinessValidationResults = businessEntityLogic.Delete(baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    workflowInstance,
                    formContent.SuccessCallbackFunction!);
                _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                return Ok(_uIContent);

            }
        }

        [HttpPost(Name = "SaveCommentIsDone")]
        public IActionResult SaveCommentIsDone(FormContent formContent)
        {
            string workflowInstanceStepCommentId = _applicationUIManager.DecryptString(formContent.ObjectId);

            //Validate the data format.
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            //Initialize the business entity factor
            BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

            using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT, null, null) as BaseBusinessLogic)
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                WorkflowInstanceStepComment baseEntity = businessEntityLogic.Get(int.Parse(workflowInstanceStepCommentId), _applicationUIManager.CurrentUserAccount.UserAccountID) as WorkflowInstanceStepComment;

                if (baseEntity == null)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                     formContent.FormEncoder,
                     formContent.SuccessCallbackFunction!,
                     workflowInstanceStepCommentId);

                    return Ok(_uIContent);
                }

                baseEntity.IsDone = bool.Parse(formContent.ComponentContents.FirstOrDefault()!
                                                            .ControlContents.FirstOrDefault()!.Content); ;

                baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);
                WorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    workflowInstance,
                    formContent.SuccessCallbackFunction!);
                _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                return Ok(_uIContent);

            }
        }
    }
}
