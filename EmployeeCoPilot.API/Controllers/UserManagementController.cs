using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCopilotEngine;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.DirectoryServices.AccountManagement;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class UserManagementController : BaseApiController
{
    private readonly AppSettings _appSettings;
    public UserManagementController(ApplicationUIManager applicationUIManager,
      UIContent uIContent,
      CacheService cacheService,
      IOptions<AppSettings> appSettings) : base(applicationUIManager, uIContent, cacheService)
    {
        _appSettings = appSettings.Value;
    }

    [HttpPost(Name = "GetUserProfile")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetUserProfile(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.USER_PROFILE_EDIT, null, null) as UserAccountBusinessLogic)
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            UserAccount user = (UserAccount)businessEntityLogic.Get(_applicationUIManager.CurrentUserAccount.UserAccountID, _applicationUIManager.CurrentUserAccount.UserAccountID);

            if (user == null)
            {
                return BadRequest();
            }

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.GetDecodedFormCode(uiRenderContainer.FormEncoder), user);

            return Ok(_uIContent);
        }

       
    }

    [HttpPost(Name = "GetUserRoles")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetUserRoles(UIRenderContainer uiRenderContainer)
    {

        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic =new UserInSystemRoleBusinessLogic())
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            UserAccount user = (UserAccount)businessEntityLogic.Get(_applicationUIManager.CurrentUserAccount.UserAccountID, _applicationUIManager.CurrentUserAccount.UserAccountID);

            BaseEntityList userRolse = new BaseEntityList();

            userRolse.List = businessEntityLogic.GetRolesByUserAccountId(_applicationUIManager.CurrentUserAccount.UserAccountID, _applicationUIManager.CurrentUserAccount.UserAccountID);

            if (userRolse == null)
            {
                return BadRequest();
            }
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.GetDecodedFormCode(uiRenderContainer.FormEncoder), userRolse);

            return Ok(_uIContent);
        }

    }

    //TODO: Need Refactor
    [HttpPost(Name = "SaveUserProfile")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveUserProfile(FormContent formContent)
    {
        _uIContent.ControlsValidations = new List<ControlValidation>();
        try
        {

            UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

            string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
            string objectId = _applicationUIManager.CurrentUserAccount.UserAccountID.ToString();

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

            using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(formCode, null, null) as BaseBusinessLogic)
            {
                ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityFactory.Context, businessEntityFactory.BusinessValidationResults);

                var applicationForm = applicationFormBusinessLogic.GetByFormCode(formCode, currentUserAccount.UserAccountID);

                _uIContent.Actions = _applicationUIManager.AuthorizeActions(applicationForm.ActionsHTML, applicationForm);

                if (_uIContent.ControlsValidations.Count == 0)
                {
                    //Convert to Recap Model.
                    UserAccount baseEntity =
                        businessEntityFactory.ConvertToModel(formContent, formCode, objectId, currentUserAccount.UserAccountID) as UserAccount;

                    //Do Business.

                    baseEntity.BusinessValidationResults = businessEntityFactory.Save(baseEntity, currentUserAccount.UserAccountID);

                    _uIContent.FormEncoder = _applicationUIManager.GenerateFormEncoder(formCode, baseEntity.GetIdentity().ToString());//set the new form encoder

                    _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());

                    //Set the business validation results
                    _uIContent.BusinessValidations = baseEntity.BusinessValidationResults;

                    //_uIContent.CallbackURL = businessEntityFactory.BuildURL(applicationForm.SaveSuccessURL, baseEntity, currentUserAccount.UserAccountID);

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

    // TODO: Husam - Remove from here and put in ServiceCatalogue after implementing user in module lookup
    [HttpPost(Name = "GetDropdownUserFullNames")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetDropdownUserFullNames(FormContent formContent)
    {
        _uIContent.FormEncoder = formContent.FormEncoder;
        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];

        using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
        {
            var users = userAccountBusinessLogic.GetUsersForLookup();
            List<LookupContainer> usersFullNamesList = new List<LookupContainer>();
            usersFullNamesList = users.Select(user =>
            {
                return new LookupContainer()
                {
                    Text = user.Name,
                    Value = user.UserAccountID.ToString(),
                };
            }).ToList();

            string autoCompleteHTML = _applicationUIManager.LoadHTML("\\UserAccountHTML\\UserFullNamesList.html");

            string searchText = string.Empty;

            if (formContent.SearchCriterias != null)
            {
                if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT) != null)
                {
                    searchText = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT).Value.ToString().ToLower();
                }
            }
            _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

            foreach (LookupContainer sector in usersFullNamesList)
            {
                if (string.IsNullOrWhiteSpace(searchText) ||
                    sector.Text.ToLower().IndexOf(searchText) != -1)
                {
                    _uIContent.HTML += _applicationUIManager.PopulateHTMLData(autoCompleteHTML, formCode, sector);
                }
            }


            return Ok(_uIContent);
        }

    }


    [HttpPost(Name = "Authenticate")]
    public IActionResult Authenticate(UIRenderContainer uiRenderContainer)
    {
        if(_appSettings.Env == "test")
        {
            try
            {

                string userName = uiRenderContainer.AdditionalData.Split('|')[0].TrimStart().TrimEnd();


                using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
                {
                    if (userAccountBusinessLogic.AuthenticateUser(userName).BusinessValidationResults.Count == 0)
                    {
                        _uIContent.Actions = "Authenticated";

                        UserAccountProfile userAccountProfile = new UserAccountProfile();

                        userAccountProfile.Username = userName;

                        _uIContent.BusinessObject = new EncrypterEngine().EncryptString(userAccountProfile.ToString(), _appSettings.EncryptionKey);

                        return Ok(_uIContent);
                    }
                    else
                    {
                        _uIContent.Actions = "UnAuthenticated";
                        return Ok(_uIContent);
                    }

                }
            }
            catch (Exception ex)
            {
                _uIContent.Actions = "Error";
                return Ok(_uIContent);
            }
        }

        try
        {
            using (var context = new PrincipalContext(ContextType.Domain, "dubailand.gov.ae"))
            {
                string userName = uiRenderContainer.AdditionalData.Split('|')[0].TrimStart().TrimEnd();

                string password = uiRenderContainer.AdditionalData.Split('|')[1].TrimStart().TrimEnd();

                bool isValid = context.ValidateCredentials(userName, password);

                if (isValid)
                {
                    _uIContent.Actions = "Authenticated";

                    UserAccountProfile userAccountProfile = new UserAccountProfile();

                    userAccountProfile.Username = userName;

                    _uIContent.BusinessObject = new EncrypterEngine().EncryptString(userAccountProfile.ToString(), _appSettings.EncryptionKey);

                    return Ok(_uIContent);
                }
                else
                {
                    _uIContent.Actions = "UnAuthenticated";
                    return Ok(_uIContent);
                }
            }
        }
        catch (Exception ex)
        {
            _uIContent.Actions = "Error";
            return Ok(_uIContent);
        }
    }

    [HttpPost(Name = "ExecutionTrailReport")]
    public IActionResult ExecutionTrailReport(UIRenderContainer uiRenderContainer)
    {
        using (ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic())
        {
            ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.Get(uiRenderContainer.ApplicationFormComponentId, _applicationUIManager.CurrentUserAccount.UserAccountID) as ApplicationFormComponent;

            UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic(applicationFormComponentBusinessLogic.Context, applicationFormComponentBusinessLogic.BusinessValidationResults);

            UserAccount userAccount = userAccountBusinessLogic.Get(_applicationUIManager.GetDecodedObjectId(uiRenderContainer.FormEncoder), _applicationUIManager.CurrentUserAccount.UserAccountID) as UserAccount;

            if (userAccount == null)
            {
                Dictionary<string, object> additionalData = new Dictionary<string, object>();

                userAccount = userAccountBusinessLogic.InitializeNewEntity(_applicationUIManager.CurrentUserAccount.UserAccountID, additionalData) as UserAccount;

            }

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.DecodeFormEncode(uiRenderContainer.FormEncoder)[0], userAccount);
        }

        return Ok(_uIContent);
    }

}
