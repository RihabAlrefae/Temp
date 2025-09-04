using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class BusinessRequirementController(UIContent uIContent,
    ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic,
    ApplicationUIManager applicationUIManager,
    CacheService cacheService) : ControllerBase
{
    private readonly UIContent _uIContent = uIContent;
    private readonly ApplicationFormComponentBusinessLogic _applicationFormComponentBusinessLogic = applicationFormComponentBusinessLogic;
    private readonly ApplicationUIManager _applicationUIManager = applicationUIManager;
    private readonly CacheService _cacheService = cacheService;

    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    [HttpPost(Name = "GetBusinessRequirement")]
    public IActionResult GetBusinessRequirement(UIRenderContainer uiRenderContainer)
    {
        ApplicationFormComponent applicationFormComponent = (ApplicationFormComponent)_applicationFormComponentBusinessLogic.Get(uiRenderContainer.ApplicationFormComponentId, _applicationUIManager.CurrentUserAccount.UserAccountID);

        BusinessRequirementBusinessLogic businessTaskBusinessLogic = new BusinessRequirementBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        int taskId = _applicationUIManager.GetDecodedObjectId(uiRenderContainer.FormEncoder);

        VW_BUSINESS_REQUIREMENT_BASIC_DETAILS businessRequirement = businessTaskBusinessLogic.GetFullBasicDetails(taskId, _applicationUIManager.CurrentUserAccount.UserAccountID) as VW_BUSINESS_REQUIREMENT_BASIC_DETAILS;

        if (businessRequirement == null)
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            additionalData.Add("OperationType", "Fetch");

            businessRequirement = businessTaskBusinessLogic.InitializeNewEntity(applicationUIManager.CurrentUserAccount.UserAccountID, additionalData) as VW_BUSINESS_REQUIREMENT_BASIC_DETAILS;
        }

        _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.GetDecodedFormCode(uiRenderContainer.FormEncoder), businessRequirement);


        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetBusinessRequirementReasons")]
    public IActionResult GetBusinessRequirementReasons(UIRenderContainer uiRenderContainer)
    {

        ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.BUSINESS_REQUIREMENT_EDIT, _applicationUIManager.CurrentUserAccount.UserAccountID);

        ApplicationFormComponent applicationFormComponent = _applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divBusinessRequirementReasons", _applicationUIManager.CurrentUserAccount.UserAccountID);

        BusinessRequirementReasonBusinessLogic businessRequirementReasonBusinessLogic = new BusinessRequirementReasonBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        int businessRequirementId = _applicationUIManager.GetDecodedObjectId(uiRenderContainer.FormEncoder);

        BaseEntityList businessRequirementReasons = new BaseEntityList();

        businessRequirementReasons.List = businessRequirementReasonBusinessLogic.GetAllByBusinessRequirementID(businessRequirementId, _applicationUIManager.CurrentUserAccount.UserAccountID);

        _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction;

        _uIContent.FormEncoder = uiRenderContainer.FormEncoder;

        _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.DecodeFormEncode(uiRenderContainer.FormEncoder)[0], businessRequirementReasons);


        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetBusinessRequirementDomains")]
    public IActionResult GetBusinessRequirementDomains(UIRenderContainer uiRenderContainer)
    {
        ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.BUSINESS_REQUIREMENT_EDIT, _applicationUIManager.CurrentUserAccount.UserAccountID);

        ApplicationFormComponent applicationFormComponent = _applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divBusinessRequirementDomains", _applicationUIManager.CurrentUserAccount.UserAccountID);

        BusinessRequirementDomainBusinessLogic businessRequirementDomainBusinessLogic = new BusinessRequirementDomainBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        int businessRequirementId = _applicationUIManager.GetDecodedObjectId(uiRenderContainer.FormEncoder);

        BaseEntityList businessRequirementDomains = new BaseEntityList();

        businessRequirementDomains.List = businessRequirementDomainBusinessLogic.GetAllByBusinessRequirementID(businessRequirementId, _applicationUIManager.CurrentUserAccount.UserAccountID);

        _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction;

        _uIContent.FormEncoder = uiRenderContainer.FormEncoder;

        _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.DecodeFormEncode(uiRenderContainer.FormEncoder)[0], businessRequirementDomains);

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetBusinessRequirementObjectives")]
    public IActionResult GetBusinessRequirementObjectives(UIRenderContainer uiRenderContainer)
    {
        ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.BUSINESS_REQUIREMENT_EDIT, _applicationUIManager.CurrentUserAccount.UserAccountID);

        ApplicationFormComponent applicationFormComponent = _applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divBusinessRequirementObjectives", _applicationUIManager.CurrentUserAccount.UserAccountID);

        BusinessRequirementObjectiveBusinessLogic businessRequirementObjectiveBusinessLogic = new BusinessRequirementObjectiveBusinessLogic(_applicationFormComponentBusinessLogic.Context, _applicationFormComponentBusinessLogic.BusinessValidationResults);

        int businessRequirementId = _applicationUIManager.GetDecodedObjectId(uiRenderContainer.FormEncoder);

        BaseEntityList businessRequirementObjectives = new BaseEntityList();

        businessRequirementObjectives.List = businessRequirementObjectiveBusinessLogic.GetAllByBusinessRequirementID(businessRequirementId, _applicationUIManager.CurrentUserAccount.UserAccountID);

        _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction;

        _uIContent.FormEncoder = uiRenderContainer.FormEncoder;

        _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.DecodeFormEncode(uiRenderContainer.FormEncoder)[0], businessRequirementObjectives);

        return Ok(_uIContent);
    }

    [HttpPost(Name = "SaveBusinessRequirementReason")]
    public IActionResult SaveBusinessRequirementReason(FormContent formContent)
    {
        _uIContent.ControlsValidations = new List<ControlValidation>();

        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);
        string objectId = _applicationUIManager.DecryptString(formContent.ObjectId);

        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }

        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_REASON, null, null) as BaseBusinessLogic)
        {
            ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityFactory.Context, businessEntityFactory.BusinessValidationResults);

            var applicationForm = applicationFormBusinessLogic.GetByFormCode(formCode, currentUserAccount.UserAccountID);

            if (_uIContent.ControlsValidations.Count == 0)
            {
                //Convert to Recap Model.
                BaseEntity baseEntity =
                    businessEntityFactory.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_REASON, objectId.ToString(), currentUserAccount.UserAccountID);

                //Do Business.
                if (baseEntity.IsNew)
                {
                    ((BusinessRequirementReason)baseEntity).BusinessRequirementID = businessRequirementId;
                }

                baseEntity.BusinessValidationResults = businessEntityFactory.Save(baseEntity, currentUserAccount.UserAccountID);

                _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                //Set the business validation results
                _uIContent.BusinessValidations = baseEntity.BusinessValidationResults;

                _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

                _uIContent.FormEncoder = formContent.FormEncoder;

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
            else
            {
                _uIContent.FormEncoder = formContent.FormEncoder;//reset the encoder

                FormInitContainer formInitContainer = new FormInitContainer();

                formInitContainer.ObjectID = objectId.ToString();
                formInitContainer.FormCode = formCode;

                BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                if (_uIContent.Actions != null)
                {
                    _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
                }
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);

    }

    [HttpPost(Name = "SaveBusinessRequirementDomain")]
    public IActionResult SaveBusinessRequirementDomain(FormContent formContent)
    {
        UIContent _uIContent = new UIContent();

        _uIContent.ControlsValidations = new List<ControlValidation>();


        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);
        string objectId = _applicationUIManager.DecryptString(formContent.ObjectId);

        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }

        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_DOMAIN, null, null) as BaseBusinessLogic)
        {
            ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityFactory.Context, businessEntityFactory.BusinessValidationResults);

            var applicationForm = applicationFormBusinessLogic.GetByFormCode(formCode, currentUserAccount.UserAccountID);

            if (_uIContent.ControlsValidations.Count == 0)
            {
                //Convert to Recap Model.
                BaseEntity baseEntity =
                    businessEntityFactory.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_DOMAIN, objectId.ToString(), currentUserAccount.UserAccountID);

                //Do Business.
                if (baseEntity.IsNew)
                {
                    ((BusinessRequirementDomain)baseEntity).BusinessRequirementID = businessRequirementId;
                }

                baseEntity.BusinessValidationResults = businessEntityFactory.Save(baseEntity, currentUserAccount.UserAccountID);

                _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                //Set the business validation results
                _uIContent.BusinessValidations = baseEntity.BusinessValidationResults;

                _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

                _uIContent.FormEncoder = formContent.FormEncoder;

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
            else
            {
                _uIContent.FormEncoder = formContent.FormEncoder;//reset the encoder

                FormInitContainer formInitContainer = new FormInitContainer();

                formInitContainer.ObjectID = objectId.ToString();
                formInitContainer.FormCode = formCode;

                BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                if (_uIContent.Actions != null)
                {
                    _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
                }
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);

    }

    [HttpPost(Name = "SaveBusinessRequirementObjective")]
    public IActionResult SaveBusinessRequirementObjective(FormContent formContent)
    {
        _uIContent.ControlsValidations = new List<ControlValidation>();


        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);
        string objectId = _applicationUIManager.DecryptString(formContent.ObjectId);

        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }

        //Validate the data format.
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_OBJECTIVE, null, null) as BaseBusinessLogic)
        {
            ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityFactory.Context, businessEntityFactory.BusinessValidationResults);

            var applicationForm = applicationFormBusinessLogic.GetByFormCode(formCode, currentUserAccount.UserAccountID);

            if (_uIContent.ControlsValidations.Count == 0)
            {
                //Convert to Recap Model.
                BaseEntity baseEntity =
                    businessEntityFactory.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_OBJECTIVE, objectId.ToString(), currentUserAccount.UserAccountID);

                //Do Business.
                if (baseEntity.IsNew)
                {
                    ((BusinessRequirementObjective)baseEntity).BusinessRequirementID = businessRequirementId;
                }

                baseEntity.BusinessValidationResults = businessEntityFactory.Save(baseEntity, currentUserAccount.UserAccountID);

                _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                //Set the business validation results
                _uIContent.BusinessValidations = baseEntity.BusinessValidationResults;

                _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

                _uIContent.FormEncoder = formContent.FormEncoder;

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
            else
            {
                _uIContent.FormEncoder = formContent.FormEncoder;//reset the encoder

                FormInitContainer formInitContainer = new FormInitContainer();

                formInitContainer.ObjectID = objectId.ToString();
                formInitContainer.FormCode = formCode;

                BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                if (_uIContent.Actions != null)
                {
                    _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
                }
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);

    }

    [HttpPost(Name = "SaveBusinessRequirement")]
    public IActionResult SaveBusinessRequirement(FormContent formContent)
    {
        UIContent _uIContent = new UIContent();
        _uIContent.ControlsValidations = new List<ControlValidation>();
        try
        {

            UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

            string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
            string objectId = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[1];

            //Authorize the request.
            List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

            if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
            {
                _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

                return Ok(_uIContent);
            }

            //Validate the data format.
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            //Initialize the business entity factor
            BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

            using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(formCode, null, null) as BaseBusinessLogic)
            {
                ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityFactory.Context, businessEntityFactory.BusinessValidationResults);

                var applicationForm = applicationFormBusinessLogic.GetByFormCode(formCode, currentUserAccount.UserAccountID);

                _uIContent.Actions = _applicationUIManager.AuthorizeActions(applicationForm.ActionsHTML, applicationForm);

                if (_uIContent.ControlsValidations.Count == 0)
                {
                    //Convert to Recap Model.
                    BusinessRequirement baseEntity =
                        businessEntityFactory.ConvertToModel(formContent, formCode, objectId, currentUserAccount.UserAccountID) as BusinessRequirement;

                    //Do Business.
                    baseEntity.RequestedByUserAccountID = _applicationUIManager.CurrentUserAccount.UserAccountID;

                    baseEntity.BusinessValidationResults = businessEntityFactory.Save(baseEntity, currentUserAccount.UserAccountID);

                    _uIContent.FormEncoder = _applicationUIManager.GenerateFormEncoder(formCode, baseEntity.GetIdentity().ToString());//set the new form encoder

                    _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                    //Set the business validation results
                    _uIContent.BusinessValidations = baseEntity.BusinessValidationResults;

                    _uIContent.CallbackURL = businessEntityFactory.BuildURL(applicationForm.SaveSuccessURL, baseEntity, currentUserAccount.UserAccountID);

                    _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
                }
                else
                {
                    _uIContent.FormEncoder = formContent.FormEncoder;//reset the encoder

                    FormInitContainer formInitContainer = new FormInitContainer();

                    formInitContainer.ObjectID = objectId;
                    formInitContainer.FormCode = formCode;

                    BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                    _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
                }
            }

            _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

            return Ok(_uIContent);
        }
        catch (Exception ex)
        {
            int exceptionLogId = new UIHelpers(_cacheService).CreateExceptionLog(ex, "SAVE_TASK", _applicationUIManager.CurrentUserAccount.UserAccountID);

            _uIContent.HTML = ApplicationUIManager.UIConstants.SYSTEM_ERROR;

            _uIContent.ObjectId = exceptionLogId.ToString();

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "DeleteBusinessRequirementReason")]
    public IActionResult DeleteBusinessRequirementReason(FormContent formContent)
    {

        _uIContent.ControlsValidations = new List<ControlValidation>();


        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessTaskId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);
        int objectId = int.Parse(_applicationUIManager.DecryptString(formContent.ObjectId));

        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }

        //Validate the data format.
        //applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_REASON, null, null) as BaseBusinessLogic)
        {
            BusinessRequirementReason businessRequirementReason = businessEntityFactory.Get(objectId, _applicationUIManager.CurrentUserAccount.UserAccountID) as BusinessRequirementReason;

            if (businessRequirementReason != null)
            {
                businessRequirementReason.BusinessValidationResults = businessEntityFactory.Delete(businessRequirementReason, _applicationUIManager.CurrentUserAccount.UserAccountID);

                _uIContent.ObjectId = _applicationUIManager.EncryptString(businessRequirementReason.GetIdentity().ToString());

                //Set the business validation results
                _uIContent.BusinessValidations = businessRequirementReason.BusinessValidationResults;

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, businessRequirementReason, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
            else
            {
                FormInitContainer formInitContainer = new FormInitContainer();

                formInitContainer.ObjectID = objectId.ToString();
                formInitContainer.FormCode = formCode;

                BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
        }

        _uIContent.FormEncoder = formContent.FormEncoder;

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);

    }

    [HttpPost(Name = "DeleteBusinessRequirementDomain")]
    public IActionResult DeleteBusinessRequirementDomain(FormContent formContent)
    {
        _uIContent.ControlsValidations = new List<ControlValidation>();

        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessTaskId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);
        int objectId = int.Parse(_applicationUIManager.DecryptString(formContent.ObjectId));

        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }

        //Validate the data format.
        //applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_DOMAIN, null, null) as BaseBusinessLogic)
        {
            BusinessRequirementDomain businessRequirementDomain = businessEntityFactory.Get(objectId, _applicationUIManager.CurrentUserAccount.UserAccountID) as BusinessRequirementDomain;

            if (businessRequirementDomain != null)
            {
                businessRequirementDomain.BusinessValidationResults = businessEntityFactory.Delete(businessRequirementDomain, _applicationUIManager.CurrentUserAccount.UserAccountID);

                _uIContent.ObjectId = _applicationUIManager.EncryptString(businessRequirementDomain.GetIdentity().ToString());

                //Set the business validation results
                _uIContent.BusinessValidations = businessRequirementDomain.BusinessValidationResults;

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, businessRequirementDomain, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
            else
            {
                FormInitContainer formInitContainer = new FormInitContainer();

                formInitContainer.ObjectID = objectId.ToString();
                formInitContainer.FormCode = formCode;

                BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                _uIContent.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, formCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
        }

        _uIContent.FormEncoder = formContent.FormEncoder;

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);

    }
    [HttpPost(Name = "DeleteBusinessRequirementObjective")]
    public IActionResult DeleteBusinessRequirementObjective(FormContent formContent)
    {
        UIContent content = new UIContent();

        content.ControlsValidations = new List<ControlValidation>();

        //Authenticate the request.
        if (!_applicationUIManager.AuthenticateRequest(formContent.FormEncoder))
        {
            content.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(content);
        }

        UserAccount currentUserAccount = applicationUIManager.CurrentUserAccount;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessTaskId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);
        int objectId = int.Parse(_applicationUIManager.DecryptString(formContent.ObjectId));

        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT) == -1)
        {
            content.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(content);
        }

        //Validate the data format.
        //applicationUIManager.ValidateDataFormat(formContent, content, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_OBJECTIVE, null, null) as BaseBusinessLogic)
        {
            BusinessRequirementObjective businessRequirementObjective = businessEntityFactory.Get(objectId, applicationUIManager.CurrentUserAccount.UserAccountID) as BusinessRequirementObjective;

            if (businessRequirementObjective != null)
            {
                businessRequirementObjective.BusinessValidationResults = businessEntityFactory.Delete(businessRequirementObjective, applicationUIManager.CurrentUserAccount.UserAccountID);

                content.ObjectId = applicationUIManager.EncryptString(businessRequirementObjective.GetIdentity().ToString());

                //Set the business validation results
                content.BusinessValidations = businessRequirementObjective.BusinessValidationResults;

                content.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(content.Actions, formCode, businessRequirementObjective, applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
            else
            {
                FormInitContainer formInitContainer = new FormInitContainer();

                formInitContainer.ObjectID = objectId.ToString();
                formInitContainer.FormCode = formCode;

                BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);//load the initial state of the object

                content.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(content.Actions, formCode, baseEntity, applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
            }
        }

        content.FormEncoder = formContent.FormEncoder;

        content.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(content);

    }


    [HttpPost(Name = "GetSectors")]
    public IActionResult GetSectors(FormContent formContent)
    {
        _uIContent.FormEncoder = formContent.FormEncoder;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementsId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);

        List<LookupContainer> sectorsList = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SECTORS);

        string autoCompleteHTML = _applicationUIManager.LoadHTML("\\BusinessRequirements\\SectorsList.html");

        string searchText = string.Empty;

        if (formContent.SearchCriterias != null)
        {
            if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT) != null)
            {
                searchText = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT).Value.ToString().ToLower();
            }
        }

        foreach (LookupContainer sector in sectorsList)
        {
            if (string.IsNullOrWhiteSpace(searchText) ||
                sector.Text.ToLower().IndexOf(searchText) != -1)
            {
                _uIContent.HTML += _applicationUIManager.PopulateHTMLData(autoCompleteHTML, formCode, sector);
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);


    }

    [HttpPost(Name = "GetDepartments")]
    public IActionResult GetDepartments(FormContent formContent)
    {
        _uIContent.FormEncoder = formContent.FormEncoder;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementsId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);

        List<LookupContainer> departmentsList = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.DEPARTMENTS);

        string autoCompleteHTML = _applicationUIManager.LoadHTML("\\BusinessRequirements\\DepartmentsList.html");

        string searchText = string.Empty;
        string sectorId = string.Empty;

        if (formContent.SearchCriterias != null)
        {
            if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT) != null)
            {
                searchText = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT).Value.ToString().ToLower();
            }

            if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SECTOR_ID) != null)
            {
                sectorId = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SECTOR_ID).Value.ToString().ToLower();
            }
        }

        foreach (LookupContainer department in departmentsList)
        {
            if ((string.IsNullOrWhiteSpace(searchText) ||
                department.Text.ToLower().IndexOf(searchText) != -1) && department.ParentValue == sectorId)
            {
                _uIContent.HTML += _applicationUIManager.PopulateHTMLData(autoCompleteHTML, formCode, department);
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetSections")]
    public IActionResult GetSections(FormContent formContent)
    {
        _uIContent.FormEncoder = formContent.FormEncoder;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementsId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);

        List<LookupContainer> sectionsList = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SECTIONS);

        string autoCompleteHTML = _applicationUIManager.LoadHTML("\\BusinessRequirements\\SectionsList.html");

        string searchText = string.Empty;
        string departmentId = string.Empty;

        if (formContent.SearchCriterias != null)
        {
            if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT) != null)
            {
                searchText = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT).Value.ToString().ToLower();
            }

            if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.DEPARTMENT_ID) != null)
            {
                departmentId = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.DEPARTMENT_ID).Value.ToString().ToLower();
            }
        }

        foreach (LookupContainer section in sectionsList)
        {
            if ((string.IsNullOrWhiteSpace(searchText) ||
                section.Text.ToLower().IndexOf(searchText) != -1) && section.ParentValue == departmentId)
            {
                _uIContent.HTML += _applicationUIManager.PopulateHTMLData(autoCompleteHTML, formCode, section);
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);


    }

}
