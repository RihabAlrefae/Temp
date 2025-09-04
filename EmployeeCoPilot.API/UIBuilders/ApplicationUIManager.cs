using DocumentFormat.OpenXml;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCopilotEngine;
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EmployeeCoPilot.API.UIBuilders
{
    public class ApplicationUIManager
    {
        private readonly AppSettings _appSettings;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CacheService _cacheService;


        public ApplicationUIManager(IOptions<AppSettings> appSettings, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor, CacheService cacheService)
        {
            _appSettings = appSettings.Value;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
            _cacheService = cacheService;
        }
        public struct UIConstants
        {
            public const string SESSION_USER_ACCOUNT = "SESSION_USER_ACCOUNT";

            public const string SESSION_PRIVATE_KEY = "SESSION_PRIVATE_KEY";

            public const string SESSION_EXPIRED = "SESSION_EXPIRED";

            public const string NOT_AUTHORIZED = "NOT_AUTHORIZED";

            public const string NOT_FOUND = "NOT_FOUND";

            public const string SYSTEM_ERROR = "SYSTEM_ERROR";

            public const string AUTHORIZATOIN_TOKENS = "AUTHORIZATOIN_TOKENS";

            public const string LOGIN_PAGE = "/Public/Login.aspx";
            public const string HOME_PAGE = "HOME_PAGE";
            public const string DEALS_LIST = "DEALS_LIST";
            public const string AGREEMENTS_LIST = "AGREEMENTS_LIST";
            public const string DEVELOPER_PAYMENTS_LIST = "DEVELOPER_PAYMENTS_LIST";

            public const string DASHBOARD = "DASHBOARD";
            public const string SYS_ADMIN = "SYS_ADMIN";

            public const string DEALS_LIST_PAGE = "/RecapDeals/DealsList.aspx";
            public const string AGREEMENTS_LIST_PAGE = "/RecapAgreements/AgreementsList.aspx";
        }

        public struct ApplicationFormTypeCodes
        {
            public const string EDIT = "EDIT";
            public const string LIST = "LIST";
            public const string DEFAULT = "DEFAULT";
        }


        public string GetPageByConstants(string pageConstant)
        {
            switch (pageConstant)
            {
                case UIConstants.AGREEMENTS_LIST:
                    return "/RecapAgreements/AgreementsList.aspx";
                case UIConstants.DEALS_LIST:
                    return "/RecapDeals/DealsList.aspx";
                case UIConstants.DEVELOPER_PAYMENTS_LIST:
                    return "/RecapDeals/DeveloperPaymentList.aspx";
                case UIConstants.DASHBOARD:
                    return "/Workspaces/AdminWorkspace.aspx";
                case UIConstants.SYS_ADMIN:
                    return "/ApplicationModules/SystemAdministration.aspx";
                default:
                    return "/Workspaces/AdminWorkspace.aspx";

            }
        }

        public struct COMMON_BUSINESS_FEATURES
        {
            public const string VIEW = "VIEW";
            public const string EDIT = "EDIT";
        }

        public string AuthorizeActions(string actionsHTML, ApplicationForm applicationForm, bool removeActionAtrributes = false)
        {
            if (!string.IsNullOrEmpty(actionsHTML))
            {
                int currentUserAccountId = CurrentUserAccount.UserAccountID;

                List<string> allAuthorizedFeatures = new List<string>();// GetAllAuthorizedFeature(recapForm.FormCode, currentUserAccountId);

                HtmlDocument doc = new HtmlDocument();

                doc.LoadHtml(actionsHTML);


                if (!string.IsNullOrEmpty(applicationForm.ReturnBackURL))
                {
                    string data_button_closeAttrName = "data-button-close";

                    HtmlNodeCollection closeActionNodes = doc.DocumentNode.SelectNodes($"//*[@{data_button_closeAttrName}]");

                    if (closeActionNodes != null)
                    {
                        foreach (var element in closeActionNodes)
                        {
                            element.Attributes.Add("data-close-url", applicationForm.ReturnBackURL);
                            element.Attributes.Add("onClick", "closeForm(this);");
                        }
                    }
                }


                string attributeName = "data-action";
                string data_action_authorize = "data-action-authorize";

                HtmlNodeCollection actionNodes = doc.DocumentNode.SelectNodes($"//*[@{attributeName}]");



                if (actionNodes != null)
                {
                    List<HtmlNode> actionsToRemove = new List<HtmlNode>();

                    foreach (var actionNode in actionNodes)
                    {
                        //string featureRequired = actionNode.Attributes[attributeName].Value;
                        string featureAction = actionNode.Attributes[attributeName].Value;
                        //string encryptedDataActionAuthorize = actionNode.Attributes[data_action_authorize].Value;
                        //string decryptedDataActionAuthorize = DecryptString(encryptedDataActionAuthorize);
                        string featureRequired = actionNode.Attributes[data_action_authorize].Value.Split('|')[1];
                        allAuthorizedFeatures = GetAllAuthorizedFeature(actionNode.Attributes[data_action_authorize].Value.Split('|')[0], currentUserAccountId);

                        if (allAuthorizedFeatures.IndexOf(featureRequired) == -1)//to be returend back as -1
                        {
                            actionsToRemove.Add(actionNode);
                        }
                        else
                        {
                            //encrypt
                            if (actionNode.Attributes["data-action-authorize"] != null)
                                actionNode.Attributes["data-action-authorize"].Value = GenerateFormActionEncoder(actionNode.Attributes["data-action-authorize"].Value + "|" + featureAction);

                            if (removeActionAtrributes ||
                                (actionNode.Attributes["data-action-remove"] != null && actionNode.Attributes["data-action-remove"].Value == "true"))
                            {
                                actionNode.Attributes.Remove("data-action-authorize");
                                actionNode.Attributes.Remove("data-action");
                                actionNode.Attributes.Remove("data-action-remove");
                            }
                        }
                    }

                    foreach (var actionNode in actionsToRemove)
                    {
                        actionNode.ParentNode.RemoveChild(actionNode);
                    }
                }
                return doc.DocumentNode.InnerHtml;
            }
            else
            {
                return string.Empty;
            }
        }

        public string EncodeDataValue(string html)
        {
            if (!string.IsNullOrEmpty(html))
            {
                HtmlDocument doc = new HtmlDocument();

                doc.LoadHtml(html);

                string attributeName = "data-value";

                HtmlNodeCollection dataValueNodes = doc.DocumentNode.SelectNodes($"//*[@{attributeName}]");

                if (dataValueNodes != null)
                {
                    foreach (var actionNode in dataValueNodes)
                    {
                        string plainDataValue = actionNode.Attributes[attributeName].Value;
                        string encryptedDataValue = EncryptString(plainDataValue);
                        actionNode.Attributes[attributeName].Value = encryptedDataValue;
                    }
                }
                return doc.DocumentNode.InnerHtml;
            }
            else
            {
                return string.Empty;
            }
        }

        private List<BaseEntity> AllBusinessObjects
        {
            get
            {
                if (_cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.BUSINESS_OBJECTS) == null)
                {
                    //Not found

                    using (BusinessObjectBusinessLogic businessObjectBusinessLogic = new BusinessObjectBusinessLogic())
                    {
                        List<BaseEntity> businessObjects = businessObjectBusinessLogic.GetAll(CurrentUserAccount.UserAccountID);

                        if (businessObjects != null)
                        {
                            _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.BUSINESS_OBJECTS,
                                businessObjects, new TimeSpan(365, 0, 0, 0));
                        }
                    }
                }

                return _cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.BUSINESS_OBJECTS);
            }
        }

        private List<BaseEntity> AllBusinessFeatures
        {
            get
            {
                if (_cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.BUSINESS_FEATURES) == null)
                {
                    //Not found

                    using (BusinessFeatureBusinessLogic businessFeatureBusinessLogic = new BusinessFeatureBusinessLogic())
                    {
                        List<BaseEntity> businessFeatures = businessFeatureBusinessLogic.GetAll(CurrentUserAccount.UserAccountID);

                        if (businessFeatures != null)
                        {
                            _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.BUSINESS_FEATURES,
                                businessFeatures, new TimeSpan(365, 0, 0, 0));
                        }
                    }
                }

                return _cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.BUSINESS_FEATURES);
            }
        }

        private List<BaseEntity> AllBusinessObjectFeatures
        {
            get
            {
                if (_cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.BUSINESS_OBJECT_FEATURES) == null)
                {
                    //Not found

                    using (BusinessObjectFeatureBusinessLogic businessObjectFeatureBusinessLogic = new BusinessObjectFeatureBusinessLogic())
                    {
                        List<BaseEntity> businessObjectFeatures = businessObjectFeatureBusinessLogic.GetAll(CurrentUserAccount.UserAccountID);

                        if (businessObjectFeatures != null)
                        {
                            _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.BUSINESS_OBJECT_FEATURES,
                                businessObjectFeatures, new TimeSpan(365, 0, 0, 0));
                        }
                    }
                }

                return _cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.BUSINESS_OBJECT_FEATURES);
            }
        }

        private List<BaseEntity> AllSystemRoleBusinessObjectFeatures
        {
            get
            {
                if (_cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.SYSTEM_ROLE_BUSINESS_OBJECT_FEATURES) == null)
                {
                    //Not found

                    using (SystemRoleBusinessObjectFeatureBusinessLogic systemRoleBusinessObjectFeatureBusinessLogic = new SystemRoleBusinessObjectFeatureBusinessLogic())
                    {
                        List<BaseEntity> businessObjects = systemRoleBusinessObjectFeatureBusinessLogic.GetAll(CurrentUserAccount.UserAccountID);

                        if (businessObjects != null)
                        {
                            _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.SYSTEM_ROLE_BUSINESS_OBJECT_FEATURES,
                                businessObjects, new TimeSpan(365, 0, 0, 0));
                        }
                    }
                }

                return _cacheService.GetCachedValue<List<BaseEntity>>(CacheServiceHelper.CachedConstants.SYSTEM_ROLE_BUSINESS_OBJECT_FEATURES);
            }
        }

        public BaseEntity GetBusinessObjectByCode(string code)
        {
            List<BaseEntity> list = this.AllBusinessObjects;

            foreach (BaseEntity baseEntity in list)
            {
                if (((BusinessObject)baseEntity).BusinessObjectCode == code)
                {
                    return baseEntity;
                }
            }

            return null;
        }

        public BaseEntity GetBusinessFeatureById(int businessFeatureId)
        {
            List<BaseEntity> list = this.AllBusinessFeatures;

            foreach (BaseEntity baseEntity in list)
            {
                if (((BusinessFeature)baseEntity).BusinessFeatureID == businessFeatureId)
                {
                    return baseEntity;
                }
            }

            return null;
        }

        public List<BusinessObjectFeature> GetFeaturesByBusinessObjectId(int businessObjectId)
        {
            List<BaseEntity> list = this.AllBusinessObjectFeatures;

            List<BusinessObjectFeature> businessObjectFeatures = new List<BusinessObjectFeature>();

            foreach (BusinessObjectFeature baseEntity in list)
            {
                if (baseEntity.BusinessObjectID == businessObjectId)
                {
                    businessObjectFeatures.Add(baseEntity);
                }
            }

            return businessObjectFeatures;
        }





        public List<string> GetAllAuthorizedFeature(string formCode, int currentUserAccountId)
        {
            List<string> allAuthorizedFeatures = new List<string>();

            List<BaseEntity> businessObjects = AllBusinessObjects;

            BusinessObject businessObject = GetBusinessObjectByCode(formCode) as BusinessObject;

            var businessObjectFeatures = GetFeaturesByBusinessObjectId(businessObject.BusinessObjectID);

            List<SystemRoleBusinessObjectFeature> filteredRolesBusinessObjectFeatures = new List<SystemRoleBusinessObjectFeature>();

            using (UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new UserInSystemRoleBusinessLogic())
            {
                var userInSystemRoles = userInSystemRoleBusinessLogic.GetByUserAccountId(currentUserAccountId, currentUserAccountId);

                var roleBusinessFeatues = this.AllSystemRoleBusinessObjectFeatures;

                foreach (UserInSystemRole userInSystemRole in userInSystemRoles)
                {
                    foreach (SystemRoleBusinessObjectFeature businessRoleBusinessObjectFeature in roleBusinessFeatues)
                    {
                        if (businessRoleBusinessObjectFeature.SystemRoleID == userInSystemRole.SystemRoleID)
                        {
                            filteredRolesBusinessObjectFeatures.Add(businessRoleBusinessObjectFeature);
                        }
                    }

                    if (businessObject != null)
                    {
                        foreach (BusinessObjectFeature businessObjectFeature in businessObjectFeatures)
                        {
                            foreach (SystemRoleBusinessObjectFeature systemRoleBusinessObjectFeature in filteredRolesBusinessObjectFeatures)
                            {
                                if (systemRoleBusinessObjectFeature.BusinessObjectFeatureID == businessObjectFeature.BusinessObjectFeatureID)
                                {
                                    var businessFeature = GetBusinessFeatureById(businessObjectFeature.BusinessFeatureID) as BusinessFeature;

                                    if (allAuthorizedFeatures.IndexOf(businessFeature.BusinessFeatureCode) == -1)
                                    {
                                        allAuthorizedFeatures.Add(businessFeature.BusinessFeatureCode);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return allAuthorizedFeatures;
        }

        public void FillLookupControl(HtmlNode lookupControlHtml, List<LookupContainer> lookupContainers, string valueToSelect, bool addSelectOption = false)
        {
            if (lookupControlHtml.Name == "select")
            {
                FillSelectControl(lookupControlHtml, lookupContainers, valueToSelect, addSelectOption);
            }
            else
            {
                string lookupEntryTemplate = lookupControlHtml.InnerHtml;
                string finalLookupValuesHTML = string.Empty;

                foreach (var lookupContainer in lookupContainers)
                {
                    finalLookupValuesHTML += lookupEntryTemplate.Replace("@LookupDisplayValue", lookupContainer.Text).Replace("@LookupID", lookupContainer.Value).Replace("@LookupCode", lookupContainer.Code);
                }

                lookupControlHtml.InnerHtml = finalLookupValuesHTML;
            }
        }

        public void FillSelectControl(HtmlNode selectHtml, List<LookupContainer> lookupContainers, string valueToSelect, bool addSelectOption = false)
        {
            if (addSelectOption)
            {
                selectHtml.InnerHtml += "<option code='' value=\"" + "" + "\">" + GetLabelValue("CommonLabels", "SELECT_OPTION") + "</option>";
            }

            foreach (var lookupContainer in lookupContainers)
            {
                if ((valueToSelect != null && valueToSelect == lookupContainer.Value) || lookupContainer.Selected == true)
                {
                    selectHtml.InnerHtml += "<option code=\"" + (lookupContainer.Code ?? "") + "\"  value=\"" + lookupContainer.Value + "\" selected>" + lookupContainer.Text + "</option>";
                }
                else
                {
                    selectHtml.InnerHtml += "<option code=\"" + (lookupContainer.Code ?? "") + "\"  value=\"" + lookupContainer.Value + "\">" + lookupContainer.Text + "</option>";
                }
            }
        }

        private UserAccount _userAccount = null;

        public UserAccount CurrentUserAccount
        {
            get
            {
                if (_userAccount == null)
                {
                    try
                    {
                        var headers = _httpContextAccessor.HttpContext?.Request.Headers;

                        if (headers == null || !headers.ContainsKey("userprofile"))
                        {
                            return null;
                        }
                        else
                        {
                            EncrypterEngine encrypterEngine = new EncrypterEngine();

                            string encryptedUserProfile = headers["userprofile"][0];

                            string decryptedUserProfile = encrypterEngine.DecryptString(encryptedUserProfile, _appSettings.EncryptionKey);

                            UserAccountProfile userAccountProfile = JsonConvert.DeserializeObject<UserAccountProfile>(decryptedUserProfile);

                            string userName = userAccountProfile.Username;

                            using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
                            {
                                UserAccount userAccount = userAccountBusinessLogic.AuthenticateUser(userName);

                                if (userAccount.BusinessValidationResults.Count(v => v.ValidationCode == UIHelpers.ErrorCodes.UNAUTHENTICATED_USER) > 0)
                                {
                                    _userAccount = new UserAccount() { UserAccountID = -1 }; //temp user account
                                    return _userAccount;
                                }
                                else
                                {
                                    _userAccount = userAccount;
                                    return _userAccount;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        new UIHelpers(_cacheService).CreateExceptionLog(ex, "Get User Account From Header", -1);
                        _userAccount = new UserAccount() { UserAccountID = -1 }; //temp user account
                        return _userAccount;
                    }
                }
                else
                {
                    return _userAccount;
                }
            }
        }

        public string GenerateFormEncoder(string formCode, string objectId)
        {
            //Guid guid = Guid.NewGuid();

            //if (HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS] == null)
            //{
            //    HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS] = new List<string>();
            //}

            //((List<string>)HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS]).Add(guid.ToString());

            //string plainFormEncoder = string.Format("{0}|{1}|{2}", formCode, objectId, guid.ToString());

            string plainFormEncoder = string.Format("{0}|{1}|{2}", formCode, objectId, _appSettings.EncryptionKey);

            return EncryptString(plainFormEncoder);
        }

        public string EncryptString(string text)
        {
            ////Get the key from the session
            //if (HttpContext.Current.Session[UIConstants.SESSION_PRIVATE_KEY] == null)
            //{
            //    Guid guid = Guid.NewGuid();

            //    HttpContext.Current.Session[UIConstants.SESSION_PRIVATE_KEY] = guid.ToString().Replace("-", "");
            //}
            //string sessionPrivateKey = HttpContext.Current.Session[UIConstants.SESSION_PRIVATE_KEY].ToString().Replace("-", "");

            return new EncrypterEngine().EncryptString(text, _appSettings.EncryptionKey);
        }

        public string DecryptString(string text)
        {
            ////Get the key from the session
            //if (HttpContext.Current.Session[UIConstants.SESSION_PRIVATE_KEY] == null)
            //{
            //    return string.Empty;//Session is expired
            //}

            //string sessionPrivateKey = HttpContext.Current.Session[UIConstants.SESSION_PRIVATE_KEY].ToString();

            return new EncrypterEngine().DecryptString(text, _appSettings.EncryptionKey);
        }

        public string GenerateFormActionEncoder(string formAction)
        {
            //Guid guid = Guid.NewGuid();

            //if (HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS] == null)
            //{
            //    HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS] = new List<string>();
            //}

            //((List<string>)HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS]).Add(guid.ToString());

            //string fromActionPlain = string.Format("{0}|{1}", formAction, guid.ToString());

            string fromActionPlain = string.Format("{0}|{1}", formAction, _appSettings.EncryptionKey);

            return EncryptString(fromActionPlain);
        }

        public bool AuthenticateRequest(string formEncoder)
        {
            //bool authenticated = false;

            string[] formEncoderFragments = DecodeFormEncode(formEncoder);

            //string token = formEncoderFragments[2];
            string formCode = formEncoderFragments[0];
            if (formCode == "Login")
                return true;

            var headers = _httpContextAccessor.HttpContext?.Request.Headers;

            if (headers == null || !headers.ContainsKey("userprofile"))
            {
                return false;
            }

            EncrypterEngine encrypterEngine = new EncrypterEngine();

            string encryptedUserProfile = headers["userprofile"][0];

            if (encryptedUserProfile is null || encryptedUserProfile is "null")
                return false;

            string decryptedUserProfile = encrypterEngine.DecryptString(encryptedUserProfile, _appSettings.EncryptionKey);

            UserAccountProfile userAccountProfile = JsonConvert.DeserializeObject<UserAccountProfile>(decryptedUserProfile);

            string userName = userAccountProfile.Username;

            using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
            {
                UserAccount userAccount = userAccountBusinessLogic.AuthenticateUser(userName);

                if (userAccount.BusinessValidationResults.Count(v => v.ValidationCode == UIHelpers.ErrorCodes.UNAUTHENTICATED_USER) > 0)
                {
                    return false;
                }
                return true;
            }

            //if (HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS] != null)
            //{
            //    if (((List<string>)HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS]).IndexOf(token) != -1)
            //    {
            //        authenticated = true;
            //    }
            //}

            //return authenticated;
            //  return true;

        }



        public bool AuthenticateFormActionRequest(string actionEncoder)
        {
            bool authenticated = false;

            string[] formEncoderFragments = DecodeFormAction(actionEncoder);

            string token = formEncoderFragments[3];

            //if (HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS] != null)
            //{
            //    if (((List<string>)HttpContext.Current.Session[UIConstants.AUTHORIZATOIN_TOKENS]).IndexOf(token) != -1)
            //    {
            //        authenticated = true;
            //    }
            //}

            return true;

        }

        public string[] DecodeFormAction(string actionEncoder)
        {
            string plainActionEncoder = DecryptString(actionEncoder);

            return plainActionEncoder.Split('|');
        }

        public string[] DecodeFormEncode(string formEncoder)
        {
            string plainFormEncoder = DecryptString(formEncoder);

            return plainFormEncoder.Split('|');
        }

        public int GetDecodedObjectId(string formEncoder)
        {
            string plainFormEncoder = DecryptString(formEncoder);

            return plainFormEncoder.Split('|')[1] == "" ? 0 : int.Parse(plainFormEncoder.Split('|')[1]);
        }

        public string GetDecodedFormCode(string formEncoder)
        {
            string plainFormEncoder = DecryptString(formEncoder);

            return plainFormEncoder.Split('|')[0];
        }

        public HtmlNodeCollection GetControlsByAttributeValue(string html, string attributeName, string attributeValue)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
            return elements;
        }
        public HtmlNodeCollection GetControlsByAttributeName(string html, string attributeName)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}]");
            return elements;
        }

        private string GetFormattedValue(string fieldName, string fieldFormat, object businessEntity)
        {
            if (businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(DateTime) ||
                businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(DateTime?))
            {
                object propertyValue = businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetValue(businessEntity, null);

                if (propertyValue != null)
                {
                    if (fieldFormat != string.Empty)
                    {
                        return ((DateTime)propertyValue).ToString(fieldFormat);
                    }
                    else
                    {
                        return ((DateTime)propertyValue).ToString("yyyy-MM-dd"); //yyyy-MM-dd
                    }
                }
                else return string.Empty;
            }
            if (businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(DateOnly) ||
                businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(DateTime?))
            {
                object propertyValue = businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetValue(businessEntity, null);

                if (propertyValue != null)
                {
                    if (fieldFormat != string.Empty)
                    {
                        return ((DateOnly)propertyValue).ToString(fieldFormat);
                    }
                    else
                    {
                        return ((DateOnly)propertyValue).ToString("yyyy-MM-dd"); //yyyy-MM-dd
                    }
                }
                else return string.Empty;
            }
            if (businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(TimeOnly) ||
                businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(TimeOnly?))
            {
                object propertyValue = businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetValue(businessEntity, null);

                if (propertyValue != null)
                {
                    if (fieldFormat != string.Empty)
                    {
                        return ((TimeOnly)propertyValue).ToString(fieldFormat);
                    }
                    else
                    {
                        return ((TimeOnly)propertyValue).ToString("HH:mm");
                    }
                }
                else return string.Empty;
            }

            else if (businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(bool) ||
                businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetGetMethod().ReturnType == typeof(bool?))
            {
                object propertyValue = businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetValue(businessEntity, null);

                if (propertyValue != null)
                    return (bool)propertyValue == true ? "true" : "false";
                else return "false";
            }
            else
            {
                object objValue = businessEntity.GetType().GetProperty(fieldName.Replace("@", "")).GetValue(businessEntity, null);

                if (objValue != null)
                {
                    if (fieldFormat != string.Empty)
                    {
                        if (fieldFormat.IndexOf("C") != -1 ||
                            fieldFormat.IndexOf("N") != -1)
                        {
                            return ((decimal)objValue).ToString(fieldFormat);
                        }
                    }

                    return objValue.ToString();
                }
                else
                {
                    return string.Empty;
                }
            }

        }
        public string PopulateLookups(string html, object businessEntity)
        {
            HtmlDocument doc = new HtmlDocument();

            doc.LoadHtml(html);

            string dataAttributeName = "data-lookup";
            string businessAttributeName = "business-lookup";
            string valueAttributeName = "value";
            string filledAttributeName = "is-filled";

            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{dataAttributeName}]");
            if (elements != null)
            {
                foreach (HtmlNode element in elements)
                {
                    if (element.Attributes[filledAttributeName] == null || element.Attributes[filledAttributeName].Value == "false")
                    {
                        string lookupCode = element.Attributes[dataAttributeName].Value;
                        string fieldName = string.Empty;
                        string propertyValue = null;
                        if (element.Attributes[valueAttributeName] != null)
                            fieldName = element.Attributes[valueAttributeName].Value;

                        string businessLookupValue = "false";
                        if (element.Attributes[businessAttributeName] != null)
                            businessLookupValue = element.Attributes[businessAttributeName].Value;

                        if (!string.IsNullOrEmpty(fieldName) && businessEntity != null)
                        {
                            propertyValue = businessEntity.GetType().GetProperty(fieldName.Replace("@", "")) != null ?
                                 GetFormattedValue(fieldName, string.Empty, businessEntity) : null;
                        }

                        if (businessLookupValue.ToLower() == "false")
                        {
                            //BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

                            // using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(lookupCode, null, null) as LookupsBusinessLogic)
                            {
                                string selectOptionAttr = "data-select-option";

                                bool selectOptionValue = false;

                                if (element.Attributes[selectOptionAttr] != null)
                                    selectOptionValue = bool.Parse(element.Attributes[selectOptionAttr].Value);

                                List<LookupContainer> list = new LookupManager(_cacheService).GetAllByLookupCode(lookupCode);

                                this.FillLookupControl(element, list, propertyValue, selectOptionValue);
                            }
                        }
                        else if (businessLookupValue.ToLower() == "true")
                        {
                            string selectOptionAttr = "data-select-option";

                            bool selectOptionValue = false;

                            if (element.Attributes[selectOptionAttr] != null)
                                selectOptionValue = bool.Parse(element.Attributes[selectOptionAttr].Value);

                            if (((BaseEntity)businessEntity).BusinessLookups.ContainsKey(lookupCode))
                            {
                                List<LookupContainer> list = ((BaseEntity)businessEntity).BusinessLookups[lookupCode];
                                this.FillLookupControl(element, list, propertyValue, selectOptionValue);
                            }
                        }
                        element.Attributes.Add(filledAttributeName, "true");
                    }
                }
            }

            return doc.DocumentNode.InnerHtml;
        }
        public string PopulateSelectControls(string html, object baseEntity)
        {
            html = PopulateLookups(html, baseEntity);

            HtmlDocument doc = new HtmlDocument();

            doc.LoadHtml(html);

            var selectNodes = doc.DocumentNode.Descendants("select");

            if (selectNodes != null)
            {
                string valueAttributeName = "value";

                foreach (var selectNode in selectNodes)
                {
                    if (selectNode.Attributes["data-lookup"] == null)
                    {
                        string fieldName = null;
                        string propertyValue = null;
                        if (selectNode.Attributes[valueAttributeName] != null)
                            fieldName = selectNode.Attributes[valueAttributeName].Value;

                        if (!string.IsNullOrEmpty(fieldName) && baseEntity != null)
                        {
                            propertyValue = baseEntity.GetType().GetProperty(fieldName.Replace("@", "")) != null ?
                                 GetFormattedValue(fieldName, string.Empty, baseEntity) : null;
                        }

                        if (propertyValue != null)
                        {
                            foreach (var optionNode in selectNode.ChildNodes.Where(n => n.OriginalName == "option"))
                            {
                                if (optionNode.Attributes["value"].Value == propertyValue)
                                {
                                    optionNode.Attributes.Add("selected", "true");
                                }
                                else
                                {
                                    optionNode.Attributes.Remove("selected");
                                }
                            }
                        }
                    }
                }
            }

            return doc.DocumentNode.InnerHtml;
        }
        public string PopulateTableHTMLData(string html, string formCode, BaseEntityList listContainer, string actionCode = null, BaseBusinessLogic businessLogicBaseClass = null)
        {
            HtmlDocument doc = new HtmlDocument();

            doc.LoadHtml(html);

            //Check if no data
            string data_found_attr = "data-found";
            string data_found_attr_value_true = "true";
            string data_found_attr_value_false = "false";

            if (listContainer != null)
            {
                if (listContainer.List == null || listContainer.List.Count == 0)
                {
                    HtmlNodeCollection noDataElements = doc.DocumentNode.SelectNodes($"//*[@{data_found_attr}='{data_found_attr_value_true}']");

                    if (noDataElements != null)
                    {
                        noDataElements[0].InnerHtml = string.Empty;
                    }
                }
                else
                {
                    HtmlNodeCollection dataElements = doc.DocumentNode.SelectNodes($"//*[@{data_found_attr}='{data_found_attr_value_false}']");

                    if (dataElements != null)
                    {
                        dataElements[0].InnerHtml = string.Empty;
                    }
                }
            }

            // Only process root-level tables in this method
            string dataAttributeName = "data-table-source";
            HtmlNodeCollection rootTables = doc.DocumentNode.SelectNodes($"//*[@{dataAttributeName}]");

            if (rootTables != null && listContainer != null && listContainer.List != null)
            {
                // Find only the top-level table (not inside another table)
                var topLevelTables = new List<HtmlNode>();
                foreach (var table in rootTables)
                {
                    bool isNested = false;
                    var parent = table.ParentNode;
                    while (parent != null)
                    {
                        if (parent.Name == "table" && parent.Attributes[dataAttributeName] != null)
                        {
                            isNested = true;
                            break;
                        }
                        parent = parent.ParentNode;
                    }

                    if (!isNested)
                    {
                        topLevelTables.Add(table);
                    }
                }

                // Process only top-level tables
                foreach (var tableElement in topLevelTables)
                {
                    string dataSourceName = tableElement.Attributes[dataAttributeName].Value;
                    string templateAttributeName = "data-template";
                    HtmlNode templateNode = tableElement.SelectSingleNode($".//*[@{templateAttributeName}]");
                    string templateHTML = templateNode.InnerHtml;

                    templateNode.InnerHtml = string.Empty;

                    int recordIndex = 1;
                    if (listContainer.List.Count == 0)
                    {
                        string rowHtml = templateHTML.Replace("@Record", (recordIndex).ToString());

                    }
                    foreach (var entity in listContainer.List)
                    {
                        string rowHtml = templateHTML.Replace("@Record", (recordIndex++).ToString());

                        // Add static_Id BEFORE PopulateHTMLData to preserve original field placeholders
                        rowHtml = AddStaticIdToElements(rowHtml, recordIndex - 1);

                        // First populate the current row with entity data
                        rowHtml = PopulateHTMLData(rowHtml, formCode, entity, true, false, null, businessLogicBaseClass);

                        // Create a document for this row to process nested tables
                        HtmlDocument rowDoc = new HtmlDocument();
                        rowDoc.LoadHtml(rowHtml);

                        // Find all nested tables in this row
                        HtmlNodeCollection nestedTables = rowDoc.DocumentNode.SelectNodes($"//*[@{dataAttributeName}]");
                        if (nestedTables != null)
                        {
                            foreach (var nestedTable in nestedTables)
                            {
                                string nestedDataSourceName = nestedTable.Attributes[dataAttributeName].Value;

                                // Get the property as a collection
                                var propertyInfo = entity.GetType().GetProperty(nestedDataSourceName);
                                if (propertyInfo != null)
                                {
                                    var nestedCollection = propertyInfo.GetValue(entity) as IEnumerable<BaseEntity>;
                                    if (nestedCollection != null && nestedCollection.Any())
                                    {
                                        // Create a temporary BaseEntityList for the nested collection
                                        var nestedListContainer = new BaseEntityList();
                                        nestedListContainer.List = nestedCollection.ToList();

                                        // Get the HTML of just this nested table
                                        string nestedTableHtml = nestedTable.OuterHtml;

                                        // IMPORTANT CHANGE: Process each nested entity individually
                                        HtmlDocument nestedDoc = new HtmlDocument();
                                        nestedDoc.LoadHtml(nestedTableHtml);

                                        var nestedTableElement = nestedDoc.DocumentNode.SelectSingleNode($"//*[@{dataAttributeName}='{nestedDataSourceName}']");
                                        if (nestedTableElement != null)
                                        {
                                            HtmlNode nestedTemplateNode = nestedTableElement.SelectSingleNode($".//*[@{templateAttributeName}]");
                                            string nestedTemplateHTML = nestedTemplateNode.InnerHtml;

                                            nestedTemplateNode.InnerHtml = string.Empty;

                                            int nestedRecordIndex = 1;
                                            foreach (var nestedEntity in nestedCollection)
                                            {
                                                string nestedRowHtml = nestedTemplateHTML.Replace("@Record", (nestedRecordIndex++).ToString());

                                                // Add static_Id BEFORE PopulateHTMLData for nested elements
                                                nestedRowHtml = AddStaticIdToElements(nestedRowHtml, nestedRecordIndex - 1);

                                                // CRITICAL FIX: Directly populate the nested entity's data
                                                nestedRowHtml = PopulateHTMLData(nestedRowHtml, formCode, nestedEntity, true, false, null, businessLogicBaseClass);

                                                var childRowHtml = ProcessNestedTables(nestedRowHtml, nestedEntity, formCode, businessLogicBaseClass, nestedRecordIndex - 1);

                                                // Process any further nested tables in this row
                                                HtmlDocument nestedRowDoc = new HtmlDocument();
                                                nestedRowDoc.LoadHtml(childRowHtml);

                                                // Add the fully populated nested row
                                                nestedTableElement.SelectSingleNode($".//*[@{templateAttributeName}]").InnerHtml += nestedRowDoc.DocumentNode.InnerHtml;
                                            }
                                        }

                                        // Replace the original nested table with the populated one
                                        nestedTable.ParentNode.InnerHtml = nestedTable.ParentNode.InnerHtml.Replace(nestedTable.OuterHtml, nestedDoc.DocumentNode.InnerHtml);
                                    }
                                    else
                                    {
                                        // If collection is empty, clear the table body
                                        if (nestedTable.SelectSingleNode($".//*[@{templateAttributeName}]") != null)
                                        {
                                            nestedTable.SelectSingleNode($".//*[@{templateAttributeName}]").InnerHtml = string.Empty;
                                        }
                                    }
                                }
                            }
                        }

                        // Add the fully populated row to the table
                        tableElement.SelectSingleNode($".//*[@{templateAttributeName}]").InnerHtml += rowDoc.DocumentNode.InnerHtml;
                    }
                    ////Check if we should add paging
                    if (listContainer != null && listContainer.List != null && listContainer.List.Count > 0 &&
                        tableElement.Attributes["data-allow-paging"] != null && tableElement.Attributes["data-allow-paging"].Value.ToLower() == "true")
                    {
                        string pagingHTML = LoadHTML("\\CommonControls\\PageControl.html");

                        pagingHTML = pagingHTML.Replace("{FORM_CODE}", formCode).Replace("[PAGING_ACTION]", actionCode); ;

                        int lastPageIndex = listContainer.TotalCount % listContainer.PageSize == 0 ?
                            (listContainer.TotalCount / listContainer.PageSize) - 1 : (listContainer.TotalCount / listContainer.PageSize);

                        pagingHTML = string.Format(pagingHTML,
                            listContainer.CurrentPageIndex == 0 ? "disabled" : "",
                            listContainer.CurrentPageIndex == 0 ? 0 : listContainer.CurrentPageIndex - 1,
                            listContainer.CurrentPageIndex == 0 ? "disabled" : "",
                            listContainer.CurrentPageIndex >= lastPageIndex ? lastPageIndex : listContainer.CurrentPageIndex + 1,
                            listContainer.CurrentPageIndex >= lastPageIndex ? "disabled" : "",
                            lastPageIndex,
                            listContainer.CurrentPageIndex >= lastPageIndex ? "disabled" : "",
                            listContainer.TotalCount,
                            listContainer.PageSize * (listContainer.CurrentPageIndex) + 1 > listContainer.TotalCount ? listContainer.TotalCount : listContainer.PageSize * (listContainer.CurrentPageIndex) + 1,
                            listContainer.PageSize * (listContainer.CurrentPageIndex + 1) > listContainer.TotalCount ? listContainer.TotalCount : listContainer.PageSize * (listContainer.CurrentPageIndex + 1));

                        tableElement.ParentNode.InnerHtml += pagingHTML;
                    }
                }
            }

            return doc.DocumentNode.InnerHtml;
        }
        public string PopulateTablePDFObjectData(string pdf, string formCode, BaseEntityList listContainer, string sourceName)
        {
            // Assume this is your root JObject or JArray
            JToken root = JToken.Parse(pdf);

            // A list to hold all the tables you find
            var tables = new List<JObject>();

            // Iterate through each top-level child in the root
            foreach (var child in root.Children())
            {
                // Check if the child is a JObject
                if (child.Type == JTokenType.Object)
                {
                    // If it's an object and it has a "table" key, add it to the list
                    var obj = (JObject)child;
                    if (obj.ContainsKey("table") || obj.ContainsKey("stack") ||
                        obj.ContainsKey("ol") || obj.ContainsKey("ul"))
                    {
                        tables.Add(obj);
                    }
                }
                // Check if the child is a JArray
                else if (child.Type == JTokenType.Array)
                {
                    // If it's an array, you'll need to decide how to process its contents.
                    // Assuming the array contains tables as well, you can iterate through it.
                    foreach (var item in child.Children<JObject>())
                    {
                        if (item.ContainsKey("table") || item.ContainsKey("stack") ||
                            item.ContainsKey("ol") || item.ContainsKey("ul"))
                        {
                            tables.Add(item);
                        }
                    }
                } else if (child.Type == JTokenType.Property) // for stack
                {
                    foreach (var item in child.Children().Children())
                    {
                        if (item.Type == JTokenType.Object)
                        {
                            var jItem = item as JObject;
                            if (jItem.ContainsKey("table") || jItem.ContainsKey("ol") || jItem.ContainsKey("ul"))
                            {
                                tables.Add(jItem);
                            }
                        }
                    }
                }
            }

            // Check for the table and data source
            if (tables == null || listContainer == null || listContainer.List == null)
            {
                // Handle no-data case or missing table
                return root.ToString();
            }

            var table = tables.FirstOrDefault(c =>  c.Value<string>("sourceName") == sourceName);

            if (table == null)
                return string.Empty;

            // The C# equivalent of templateNode = tableElement.SelectSingleNode(...)
            // Find the body array within the table
            

            // check how many header row we have
            var headerRowsCount = 0;
            var templateRowIndex = 0;
            JToken templateRow;
            JArray body= new JArray();
            if (table.ContainsKey("table"))
            {
                body = (JArray)table["table"]["body"];
                headerRowsCount = (int)table["table"]["headerRows"];
                templateRowIndex = headerRowsCount;
                templateRow = body[templateRowIndex] as JArray;
                if (templateRow != null)
                {
                    // Remove the template row from the body.
                    body.RemoveAt(templateRowIndex);
                }
            }
            else
            {
                if (table.ContainsKey("ol"))
                    body = (JArray)table["ol"];
                else if (table.ContainsKey("ul"))
                    body = (JArray)table["ul"];
                else if(table.ContainsKey("stack"))
                    body = (JArray)table["stack"];

                 templateRow = body[templateRowIndex] as JObject;
                if (templateRow != null)
                {
                    // Remove the template row from the body.
                    body.RemoveAt(templateRowIndex);
                }
            }


            int recordNum = 1;
            foreach (var entity in listContainer.List)
            {
                // STEP 1: Serialize the template row to a string
                string rowTemplateString = templateRow.ToString(Formatting.None);

                // STEP 2: Pass the serialized string and the entity to your existing method
                // Assume PopulatePDFData exists and modifies the string in place
                string populatedRowString = PopulatePDFData(rowTemplateString, formCode, entity, recordNum);

                // STEP 3: Deserialize the result back into a JToken
                if (!string.IsNullOrEmpty(populatedRowString))
                {
                    JToken populatedRowToken = JToken.Parse(populatedRowString);


                    //if(populatedRowToken.Type == JTokenType.Object)
                    //    populatedRowToken = populatedRowToken as JObject;
                    //if(populatedRowToken.Type == JTokenType.Array)

                    // Add the new row to the body
                    body.Add(populatedRowToken);
                    recordNum++;
                }
            }
                        
            return root.ToString();
        }

        // add static_Id to elements
        private string AddStaticIdToElements(string html, int rowNumber)
        {
            HtmlDocument tempDoc = new HtmlDocument();
            tempDoc.LoadHtml(html);
            var inputNodes = tempDoc.DocumentNode.SelectNodes("//input[@id] | //select[@id] | //textarea[@id] | //a[@id] | //button[@id]");
            if (inputNodes != null)
            {
                foreach (var inputNode in inputNodes)
                {
                    string elementId = inputNode.GetAttributeValue("id", "");
                    if (!string.IsNullOrEmpty(elementId))
                    {
                        // Remove all @ placeholders and everything after them to get base name
                        string baseId = elementId;
                        int atIndex = baseId.IndexOf("@");
                        if (atIndex != -1)
                        {
                            baseId = baseId.Substring(0, atIndex);
                        }
                        inputNode.SetAttributeValue("static_Id", $"{baseId}{rowNumber}");
                    }
                }
            }
            return tempDoc.DocumentNode.InnerHtml;
        }

        private string ProcessNestedTables(string html, object parentEntity, string formCode, BaseBusinessLogic businessLogicBaseClass, int rowNumber = 0)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);

            string dataAttributeName = "data-table-source";
            HtmlNodeCollection nestedTables = doc.DocumentNode.SelectNodes($"//*[@{dataAttributeName}]");

            if (nestedTables != null)
            {
                foreach (var tableElement in nestedTables)
                {
                    string nestedDataSourceName = tableElement.Attributes[dataAttributeName].Value;

                    // Get the property value (should be a collection)
                    var propertyInfo = parentEntity.GetType().GetProperty(nestedDataSourceName);
                    if (propertyInfo != null)
                    {
                        var nestedCollection = propertyInfo.GetValue(parentEntity) as IEnumerable<BaseEntity>;
                        if (nestedCollection != null && nestedCollection.Any())
                        {
                            string nestedTemplateHTML = tableElement.ChildNodes["tbody"].InnerHtml;
                            tableElement.ChildNodes["tbody"].InnerHtml = string.Empty;

                            int nestedRecordIndex = 1;
                            foreach (var childEntity in nestedCollection)
                            {
                                string childRowHtml = nestedTemplateHTML.Replace("@Record", (nestedRecordIndex++).ToString());

                                // Add static_Id BEFORE PopulateHTMLData for deeply nested elements
                                childRowHtml = AddStaticIdToElements(childRowHtml, nestedRecordIndex - 1);

                                // Populate this child row with its data
                                childRowHtml = PopulateHTMLData(childRowHtml, formCode, childEntity, true, false, null, businessLogicBaseClass);

                                // Recursively process any nested tables in this child row
                                childRowHtml = ProcessNestedTables(childRowHtml, childEntity, formCode, businessLogicBaseClass, nestedRecordIndex - 1);

                                // Add the fully populated child row to the nested table
                                tableElement.ChildNodes["tbody"].InnerHtml += childRowHtml;
                            }
                        }
                    }
                }
            }

            return doc.DocumentNode.InnerHtml;
        }


        public string PopulateHTMLData(string html, string formCode, object businessEntity, bool ignoreAuthorization = false, bool removeActionAttributes = false, string paginationActionCode = null, BaseBusinessLogic businessLogicBaseClass = null)
        {
            // First, populate table data and select controls with business entity data
            html = PopulateTableHTMLData(html, formCode, businessEntity as BaseEntityList, paginationActionCode);
            html = PopulateSelectControls(html, businessEntity);

            // Create a working copy of the HTML to search for field placeholders
            // This prevents modifying the string we're iterating over
            string htmlTemplate = html;

            // Loop through the HTML template to find and replace field placeholders
            // Placeholders are in the format "@fieldName" or "@fieldName:format" enclosed in quotes
            while (htmlTemplate.IndexOf("\"@") != -1)
            {
                // Find the start position of the field placeholder (including the quote)
                int startIndex = htmlTemplate.IndexOf("\"@");

                // Find the closing quote after the field name
                int endIndex = htmlTemplate.IndexOf("\"", startIndex + 1);

                // Safety check: if no closing quote found, break to prevent infinite loop
                if (endIndex == -1)
                    break; // Malformed template, exit to prevent infinite loop

                // Extract the field name with optional format (excluding the quotes)
                // Example: "@CustomerName:uppercase" or "@OrderDate:MM/dd/yyyy"
                string fieldNameWithFormat = htmlTemplate.Substring(startIndex + 1, endIndex - startIndex - 1);

                // Split the field name and format using colon as delimiter
                int separatorIndex = fieldNameWithFormat.IndexOf(':');
                string fieldName = separatorIndex >= 0 ? fieldNameWithFormat.Substring(0, separatorIndex) : fieldNameWithFormat; // The field name part (e.g., "@CustomerName")
                string fieldFormat = separatorIndex >= 0 ? fieldNameWithFormat.Substring(separatorIndex + 1) : string.Empty; // The format part (e.g., "uppercase")

                // Remove the @ prefix from field name to match actual property names
                string cleanFieldName = fieldName.Replace("@", "");

                // Use reflection to check if the property exists on the business entity
                var property = businessEntity.GetType().GetProperty(cleanFieldName);
                if (property == null)
                {
                    // If property doesn't exist, skip this placeholder and continue searching
                    // Move past the current placeholder to avoid infinite loop
                    htmlTemplate = htmlTemplate.Substring(endIndex + 1);
                    continue;
                }

                // Get the formatted value from the business entity property
                string propertyValue = GetFormattedValue(fieldName, fieldFormat, businessEntity);

                // Check if the property value itself starts with @ and remove it if present
                // This handles cases where the property value might contain unwanted @ prefixes
                if (!string.IsNullOrEmpty(propertyValue) && propertyValue.StartsWith("@"))
                {
                    propertyValue = propertyValue.Substring(1);
                }

                // Replace the placeholder in both the working template and the main HTML
                // Handle both original case and lowercase versions for case-insensitive matching
                htmlTemplate = htmlTemplate.Replace(fieldNameWithFormat, propertyValue);
                htmlTemplate = htmlTemplate.Replace(fieldNameWithFormat.ToLower(), propertyValue);

                // Apply the same replacements to the main HTML string that will be returned
                html = html.Replace(fieldNameWithFormat, propertyValue);
                html = html.Replace(fieldNameWithFormat.ToLower(), propertyValue);
            }


            //replace the known place holder
            if (businessEntity != null)
            {
                string entityId = ((BaseEntity)businessEntity).GetIdentity().ToString();

                if (!string.IsNullOrEmpty(entityId))
                {
                    html = html.Replace("@EntityId", entityId);
                }
            }

            if (this.CurrentUserAccount != null)
            {
                html = html.Replace("[@CURRENT_USER_NAME]", this.CurrentUserAccount.Name);
            }


            if (!ignoreAuthorization)
            {
                //Remove the actions if not authroized
                ApplicationForm applicationForm = new ApplicationForm();
                applicationForm.FormCode = formCode;
                html = this.AuthorizeActions(html, applicationForm, removeActionAttributes);

                //encode data-value attribute
                html = this.EncodeDataValue(html);
            }


            //set the required field marke
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elementsWithDataRequired = doc.DocumentNode.SelectNodes($"//*[@{"data-required"}]");
            string forAttribute = "for";
            if (elementsWithDataRequired != null)
            {
                foreach (var elementWithDataRequired in elementsWithDataRequired)
                {
                    if (elementWithDataRequired.Attributes["id"] != null)
                    {
                        HtmlNode labelElement = doc.DocumentNode.SelectSingleNode($"//*[@{forAttribute}='{elementWithDataRequired.Attributes["id"].Value}']");
                        if (labelElement != null)
                        {
                            labelElement.Attributes["class"].Value = labelElement.Attributes["class"].Value + " leftBorderRequired";
                            //labelElement.Attributes["value"].Value = labelElement.Attributes["value"].Value + " *";
                        }
                    }
                }
            }

            ///
            #region in case of checkbox

            var checkboxNodes = doc.DocumentNode
                .Descendants("input")
                .Where(node => node.Attributes["type"].Value == "checkbox");
            if (checkboxNodes != null)
            {
                foreach (var optionNode in checkboxNodes)
                {
                    if (optionNode.Attributes["value"] != null)
                    {

                        if (optionNode.Attributes["value"].Value == "true")
                        {
                            optionNode.Attributes.Add("checked", "true");
                        }
                        else
                        {
                            optionNode.Attributes.Remove("checked");
                        }

                    }
                }
            }

            #endregion
            html = doc.DocumentNode.InnerHtml;


            //Add data-action-authroize data + show/ hide the action based on entity status
            BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();
            if (businessLogicBaseClass == null)
            {
                using (var businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(formCode, null, null, _cacheService) as BaseBusinessLogic)
                {
                    html = businessEntityFactory.AdjustFormActionsToEntityStatus(html, formCode, (BaseEntity)businessEntity, this.CurrentUserAccount.UserAccountID);
                }
            }
            else
            {
                BaseBusinessLogic businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(formCode, businessLogicBaseClass.Context, businessLogicBaseClass.BusinessValidationResults) as BaseBusinessLogic;
                html = businessEntityFactory.AdjustFormActionsToEntityStatus(html, formCode, (BaseEntity)businessEntity, this.CurrentUserAccount.UserAccountID);
            }

            //data-action atrribute should be removed or encrypted

            //translation
            html = TranslateHTML(html);

            return html;
        }


        public string PopulatePDF(string pdfContent, string pdfLayout, string formCode, object businessEntity)
        {
            string populatedPdfData = PopulatePDFData(pdfContent, formCode, businessEntity);

            populatedPdfData = ReverseColumns(populatedPdfData);
            string fullPdf = pdfLayout.Replace("[PDF_CONTENT]", populatedPdfData);
            return fullPdf;
        }
        public string PopulatePDFData(string pdf, string formCode, object businessEntity, int recordNumber = 1)
        {
            // First, populate table data and select controls with business entity data
            // loop in properties of report object, and populate the list of them
            foreach (var businessEntityProperty in businessEntity.GetType().GetProperties())
            {
                if (businessEntityProperty.PropertyType.IsGenericType &&
                    businessEntityProperty.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    if (businessEntityProperty.Name == "BusinessValidationResults")
                        continue;
                    var originalList = businessEntityProperty.GetValue(businessEntity) as System.Collections.IEnumerable;
                    if (originalList != null)
                    {
                        var listValue = originalList.Cast<BaseEntity>().ToList();
                        if (listValue != null)
                        {
                            string propertyName = businessEntityProperty.Name;
                            pdf = PopulateTablePDFObjectData(pdf, formCode, new BaseEntityList() { List = listValue }, propertyName);
                        }
                    }
                }
            }

            // Create a working copy of the HTML to search for field placeholders
            // This prevents modifying the string we're iterating over
            pdf = pdf.Replace("@Record", recordNumber.ToString());
            string pdfTemplate = pdf;

            // Loop through the HTML template to find and replace field placeholders
            // Placeholders are in the format "@fieldName" or "@fieldName:format" enclosed in quotes
            while (pdfTemplate.IndexOf("\"@") != -1)
            {
                // Find the start position of the field placeholder (including the quote)
                int startIndex = pdfTemplate.IndexOf("\"@");

                // Find the closing quote after the field name
                int endIndex = pdfTemplate.IndexOf("\"", startIndex + 1);

                // Safety check: if no closing quote found, break to prevent infinite loop
                if (endIndex == -1)
                    break; // Malformed template, exit to prevent infinite loop

                // Extract the field name with optional format (excluding the quotes)
                // Example: "@CustomerName:uppercase" or "@OrderDate:MM/dd/yyyy"
                string fieldNameWithFormat = pdfTemplate.Substring(startIndex + 1, endIndex - startIndex - 1);

                // Split the field name and format using colon as delimiter
                int separatorIndex = fieldNameWithFormat.IndexOf(':');
                string fieldName = separatorIndex >= 0 ? fieldNameWithFormat.Substring(0, separatorIndex) : fieldNameWithFormat; // The field name part (e.g., "@CustomerName")
                string fieldFormat = separatorIndex >= 0 ? fieldNameWithFormat.Substring(separatorIndex + 1) : string.Empty; // The format part (e.g., "uppercase")

                // Remove the @ prefix from field name to match actual property names
                string cleanFieldName = fieldName.Replace("@", "");

                // Use reflection to check if the property exists on the business entity
                var property = businessEntity.GetType().GetProperty(cleanFieldName);
                if (property == null)
                {
                    // If property doesn't exist, skip this placeholder and continue searching
                    // Move past the current placeholder to avoid infinite loop
                    pdfTemplate = pdfTemplate.Substring(endIndex + 1);
                    continue;
                }

                // Get the formatted value from the business entity property
                string propertyValue = GetFormattedValue(fieldName, fieldFormat, businessEntity);
                if (property.PropertyType == typeof(string))
                {
                    
                    if (string.IsNullOrEmpty(propertyValue))
                        propertyValue = "ـــــ";
                    else if (propertyValue.Contains("\""))
                        propertyValue = propertyValue.Replace("\"", "\\\"");
                    else if (propertyValue.Contains("\'"))
                        propertyValue = propertyValue.Replace("\'", "\\\'");
                    propertyValue = ConvertAndReverseNumbers(propertyValue);
                }
                   
                // Check if the property value itself starts with @ and remove it if present
                // This handles cases where the property value might contain unwanted @ prefixes
                if (!string.IsNullOrEmpty(propertyValue) && propertyValue.StartsWith("@"))
                {
                    propertyValue = propertyValue.Substring(1);
                }

                // Replace the placeholder in both the working template and the main HTML
                // Handle both original case and lowercase versions for case-insensitive matching
                
                pdfTemplate = pdfTemplate.Replace(fieldNameWithFormat, propertyValue);
                pdfTemplate = pdfTemplate.Replace(fieldNameWithFormat.ToLower(), propertyValue);

                // Apply the same replacements to the main HTML string that will be returned
                pdf = pdf.Replace(fieldNameWithFormat, propertyValue);
                pdf = pdf.Replace(fieldNameWithFormat.ToLower(), propertyValue);
            }

           


            //replace the known place holder
            if (businessEntity != null)
            {
                string entityId = ((BaseEntity)businessEntity).GetIdentity().ToString();

                if (!string.IsNullOrEmpty(entityId))
                {
                    pdf = pdf.Replace("@EntityId", entityId);
                }
            }

            if (this.CurrentUserAccount != null)
            {
                pdf = pdf.Replace("[@CURRENT_USER_NAME]", this.CurrentUserAccount.Name);
            }

            //translation
            pdf = TranslatePDF(pdf);

            return pdf;
        }



        public string TranslateHTML(string html, string language = "ar")
        {
            string pattern = @"\[@Resources:\s*([\w]+),\s*([\w]+)\]";

            // Use Regex to match and extract the desired part
            foreach (Match match in Regex.Matches(html, pattern))
            {
                if (match.Groups.Count > 1) // Ensure there's a group to extract
                {
                    string labelValue = GetLabelValue(match.Groups[1].Value.TrimStart().TrimEnd(),
                        match.Groups[2].Value.TrimStart().TrimEnd(), language);

                    html = html.Replace(match.Groups[0].Value, labelValue);
                }
            }

            return html;
        }

        public string TranslatePDF(string html, string language = "ar")
        {
            string pattern = @"\[@Resources:\s*([\w]+),\s*([\w]+)\]";

            // Use Regex to match and extract the desired part
            foreach (Match match in Regex.Matches(html, pattern))
            {
                if (match.Groups.Count > 1) // Ensure there's a group to extract
                {
                    string labelValue = GetLabelValue(match.Groups[1].Value.TrimStart().TrimEnd(),
                        match.Groups[2].Value.TrimStart().TrimEnd(), language);

                   // labelValue = language == "ar" ? ReverseString(labelValue) : labelValue;

                    html = html.Replace(match.Groups[0].Value, labelValue);
                }
            }

            return html;
        }


        private List<LabelResource> GetLabelResources(string resouceFile)
        {
            if (_cacheService.GetCachedValue<List<LabelResource>>(resouceFile) == null)
            {
                //Not found
                string htmlResourcesPath = _appSettings.HTMLResourcesPath;

                string resourcePath = _env.ContentRootPath + htmlResourcesPath + resouceFile + ".json";

                StreamReader streamReader = new StreamReader(resourcePath);

                string cardsDefinitionJSON = streamReader.ReadToEnd();

                streamReader.Close();

                List<LabelResource> labelResources = JsonConvert.DeserializeObject<List<LabelResource>>(cardsDefinitionJSON);

                _cacheService.SetCachedValue(resouceFile,
                            labelResources, new TimeSpan(365, 0, 0, 0));

            }

            return _cacheService.GetCachedValue<List<LabelResource>>(resouceFile);
        }

        public string GetLabelValue(string resouceFile, string key, string language = "ar", params string[] args)
        {
            LabelResource labelResource = GetLabelResources(resouceFile).FirstOrDefault(f => f.Key == key);

            if (labelResource == null)
            {

                return key;
            }
            else
            {
                string template = language.ToLower() == "ar" ? labelResource.ValueAr : labelResource.ValueEn;

                return (args != null && args.Length > 0)
                      ? string.Format(template, args)
                      : template;
            }
        }

        public string LoadHTML(string htmlPath)
        {
            string htmlTemplatesPath = _appSettings.HTMLTemplatesPath;
            StreamReader streamReader = new StreamReader(_env.ContentRootPath + htmlTemplatesPath + htmlPath);
            string html = streamReader.ReadToEnd();
            streamReader.Close();
            return html;
        }

        public string LoadPDFObject(string pdfObjPath)
        {
            string pdfTemplatesPath = _appSettings.PDFTemplatePath;
            StreamReader streamReader = new StreamReader(_env.ContentRootPath + pdfTemplatesPath + pdfObjPath);
            string html = streamReader.ReadToEnd();
            streamReader.Close();
            return html;
        }



        public void ValidateDataFormat(FormContent formContent, UIContent content, int operatingUserId)
        {

            using (ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic())
            {
                ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(applicationFormComponentBusinessLogic.Context, applicationFormComponentBusinessLogic.BusinessValidationResults);

                ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(DecodeFormEncode(formContent.FormEncoder)[0], operatingUserId);

                foreach (ComponentContent componentContent in formContent.ComponentContents)
                {
                    ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, componentContent.ComponentUnqiueId, operatingUserId);

                    if (applicationFormComponent != null)
                    {
                        string htmlContent = LoadHTML(applicationFormComponent.EditHTML);// "<div class=\"row\">\r\n    <div class=\"col-xl-6\">\r\n        <div id=\"panel-1\" class=\"panel\">\r\n            <div class=\"panel-hdr\">\r\n                <h2>General <span class=\"fw-300\"><i>inputs</i></span>\r\n                </h2>\r\n            </div>\r\n            <div class=\"panel-container show\">\r\n                <div class=\"panel-content\">\r\n                    <div class=\"form-group\">\r\n<label class=\"form-label\" for=\"validationDefault01\">First name</label>\r\n<input type=\"text\" class=\"form-control\" id=\"validationDefault01\" placeholder=\"First name\" value=\"@Name\" data-required=\"true\" data-input=\"Name\">\r\n                    </div>\r\n                    <div class=\"form-group\">\r\n                        <label class=\"form-label\" for=\"example-date\">Date</label>\r\n                        <input class=\"form-control\" id=\"example-date\" type=\"date\" name=\"date\" value=\"@LoggedDate\" data-required=\"true\" data-input=\"LoggedDate\">\r\n                    </div>\r\n\r\n                </div>\r\n\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n \r\n<div class=\"panel-content border-faded border-left-0 border-right-0 border-bottom-0 d-flex flex-row\">\r\n    <button class=\"btn btn-primary ml-auto\" onClick=\"event.preventDefault(); validateForm();\">Submit form</button>\r\n</div>";
                        HtmlDocument doc = new HtmlDocument();
                        doc.LoadHtml(htmlContent);

                        #region Check Required Fields
                        string attributeName = "data-required";
                        string attributeValue = "true";
                        HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
                        if (elements != null && elements.Count > 0)
                        {
                            foreach (HtmlNode element in elements)
                            {
                                ControlContent controlToValidate = componentContent.ControlContents.FirstOrDefault(e => e.ControlId == element.Attributes["id"].Value ||
                                e.PropertyName == element.Attributes["data-input"].Value);
                                if (controlToValidate != null)
                                {
                                    HtmlNode controlHTMLNode = doc.DocumentNode.SelectSingleNode($"//*[@data-input='{controlToValidate.PropertyName}']");

                                    if (controlToValidate == null || controlHTMLNode == null ||
                                        string.IsNullOrWhiteSpace(controlToValidate.Content))
                                    {
                                        content.ControlsValidations.Add(
                                            new ControlValidation()
                                            {
                                                ControlId = controlToValidate.ControlId,
                                                ValidationText = GetLabelValue("CommonLabels", "FIELD_IS_REQUIRED")
                                            });
                                    }
                                }
                            }
                        }
                        #endregion

                        #region Check Regex Fields
                        attributeName = "data-pattern";

                        elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}]");
                        if (elements != null)
                        {
                            foreach (HtmlNode element in elements)
                            {
                                ControlContent controlToValidate = componentContent.ControlContents.FirstOrDefault(e => e.ControlId == element.Attributes["id"].Value ||
                                e.PropertyName == element.Attributes["data-input"].Value);
                                if (controlToValidate != null)
                                {
                                    HtmlNode controlHTMLNode = doc.DocumentNode.SelectSingleNode($"//*[@data-input='{controlToValidate.PropertyName}']");

                                    if (controlToValidate != null && controlHTMLNode != null &&
                                        !string.IsNullOrEmpty(controlToValidate.Content.TrimStart().TrimEnd()))
                                    {
                                        if (!IsValidRegex(controlToValidate.Content, element.Attributes[attributeName].Value))
                                        {
                                            content.ControlsValidations.Add(
                                                new ControlValidation()
                                                {
                                                    ControlId = controlToValidate.ControlId,
                                                    ValidationText = GetLabelValue("CommonLabels", "FIELD_IS_NOT_VALID")
                                                });
                                        }
                                    }
                                }
                            }
                        }
                        #endregion

                    }
                }

            }
        }

        static bool IsValidRegex(string content, string pattern)
        {
            // Create a regex object with the specified pattern
            Regex regex = new Regex(pattern, RegexOptions.Compiled);

            // Use the regex.IsMatch() method to check if the email matches the pattern
            return regex.IsMatch(content);
        }


        private static void ReverseColumnsRecursive(JToken token)
        {
            // Base case for recursion: if the token is null or a value type, stop.
            if (token == null || token.Type != JTokenType.Object && token.Type != JTokenType.Array && token.Type != JTokenType.Property)
            {
                return;
            }

            // Check if the current token is a JObject.
            if (token.Type == JTokenType.Object)
            {
                JObject jObject = (JObject)token;
                // Check for the "columns" property.
                JToken columnsToken = jObject["columns"];

                // If "columns" exists and is a JArray, reverse it.
                if (columnsToken != null && columnsToken.Type == JTokenType.Array)
                {
                    JArray columnsArray = (JArray)columnsToken;
                    JArray reversedArray = new JArray(columnsArray.Reverse());
                    jObject["columns"] = reversedArray;
                }
            }

            if (token.Type == JTokenType.Property )
            {
                if( token.Path == "stack")
                {
                    JProperty jObject = (JProperty)token;
                    // Check for the "columns" property.
                    JToken columnsToken = jObject["columns"];

                    // If "columns" exists and is a JArray, reverse it.
                    if (columnsToken != null && columnsToken.Type == JTokenType.Array)
                    {
                        JArray columnsArray = (JArray)columnsToken;
                        JArray reversedArray = new JArray(columnsArray.Reverse());
                        jObject["columns"] = reversedArray;
                    }
                }
            }



            // Recursively call this method for all children of the current token.
            // This ensures every part of the JSON tree is traversed.
            foreach (JToken child in token.Children())
            {
                ReverseColumnsRecursive(child);
            }
        }

        /// <summary>
        /// The public method to be called. It accepts a JSON string,
        /// reverses the columns, and returns the modified JSON string.
        /// </summary>
        /// <param name="pdfContent">The input JSON string representing the PDF content.</param>
        /// <returns>The modified JSON string with reversed columns.</returns>
        static string ReverseColumns(string pdfContent)
        {
            JToken root = JToken.Parse(pdfContent);
            ReverseColumnsRecursive(root);
            return root.ToString(Formatting.Indented);
        }

        static string ConvertEnglishToArabicNumbers(string input)
        {
            Regex letterRegex = new Regex(@"\p{L}", RegexOptions.Compiled);
            Regex numberRegex = new Regex(@"[0-9]");
            Dictionary<char, char> EnglishToArabic = new Dictionary<char, char>()
            {
                {'0', '٠'},
                {'1', '١'},
                {'2', '٢'},
                {'3', '٣'},
                {'4', '٤'},
                {'5', '٥'},
                {'6', '٦'},
                {'7', '٧'},
                {'8', '٨'},
                {'9', '٩'}
            };
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }
            // Use the regex patterns to check for matches
            bool hasLetters = letterRegex.IsMatch(input);
            bool hasNumbers = numberRegex.IsMatch(input);

            // Return true only if both conditions are met
            if (!(hasLetters && hasNumbers))
                return input;

            var builder = new StringBuilder();
            foreach (char c in input)
            {
                if (EnglishToArabic.TryGetValue(c, out char arabicChar))
                {
                    builder.Append(arabicChar);
                }
                else
                {
                    builder.Append(c);
                }
            }
            return builder.ToString();
        }

        static string ConvertAndReverseNumbers(string input)
        {
            Regex letterRegex = new Regex(@"\p{L}", RegexOptions.Compiled);
            Regex numberRegex = new Regex(@"[0-9]+");
            Dictionary<char, char> EnglishToArabic = new Dictionary<char, char>()
            {
                {'0', '٠'},
                {'1', '١'},
                {'2', '٢'},
                {'3', '٣'},
                {'4', '٤'},
                {'5', '٥'},
                {'6', '٦'},
                {'7', '٧'},
                {'8', '٨'},
                {'9', '٩'}
            };
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }
            // Use the regex patterns to check for matches
            bool hasLetters = letterRegex.IsMatch(input);
            bool hasNumbers = numberRegex.IsMatch(input);

            // Return true only if both conditions are met
            if (!(hasLetters && hasNumbers))
                return input;

            return numberRegex.Replace(input, match =>
            {
                string numbers = match.Value;
                var builder = new StringBuilder();

                // Convert and reverse the numbers
                for (int i = numbers.Length - 1; i >= 0; i--)
                {
                    if (EnglishToArabic.TryGetValue(numbers[i], out char arabicChar))
                    {
                        builder.Append(arabicChar);
                    }
                }
                return builder.ToString();
            });
        }
        static string ReverseString(string str)
        {
            // Return the original input if it's not a valid string.
            if (string.IsNullOrWhiteSpace(str))
            {
                return str;
            }

            // Handle multiline strings.
            if (str.Contains('\n'))
            {
                // Split the string into an array of lines.
                string[] lines = str.Split('\n');

                // Use LINQ to process each line.
                string[] reversedLines = lines.Select(line => {

                    // This logic mirrors your JavaScript to handle spaces.
                    int firstSpaceIndex = line.IndexOf(' ');
                    if (firstSpaceIndex != -1)
                    {
                        string part1 = line.Substring(0, firstSpaceIndex + 1);
                        string part2 = line.Substring(firstSpaceIndex + 1);
                        line = part1 + " " + part2;
                    }

                    // Split the words, reverse them, and join them back together.
                    return string.Join(" ", line.Split(' ').Reverse());
                }).ToArray();

                // Join the reversed lines back with newlines.
                return string.Join("\n", reversedLines);
            }

            // This logic mirrors your JavaScript for a single-line string.
            int firstSpaceIndex = str.IndexOf(' ');
            if (firstSpaceIndex != -1)
            {
                string part1 = str.Substring(0, firstSpaceIndex + 1);
                string part2 = str.Substring(firstSpaceIndex + 1);
                str = part1 + " " + part2;
            }

            // Reverse the words and return the result.
            return string.Join(" ", str.Split(' ').Reverse());
        }
    }
}
