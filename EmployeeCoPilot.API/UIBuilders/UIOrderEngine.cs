using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCopilotEngine;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Web;

namespace EmployeeCoPilot.API.UIBuilders
{
    public class UIOrderEngine
    {
        private readonly AppSettings _appSettings;
        private readonly IWebHostEnvironment _env;
        private readonly CacheService _cacheService;

        public string encryptionKey = "9c0ef28fdeee4c2589afced8de8f0027";

        public UIOrderEngine(AppSettings appSettings, IWebHostEnvironment env, CacheService cacheService)
        {
            _appSettings = appSettings;
            _env = env;
            _cacheService = cacheService;
        }
        public BarChartCardBuilderResponse ExecuteOrder(OrderContainerRequest orderContainerRequest)
        {
            // to get suggestions text for generating rports 
            DataLoader dataLoader = new DataLoader();
            OrderMatcher orderMatcher = new OrderMatcher(_env.ContentRootPath + _appSettings.EngineSettingPath, _env.ContentRootPath + _appSettings.OrdersDefinitionsPath);
            string ordersDefinitionPath = _env.ContentRootPath + _appSettings.DataPath;// ConfigurationSettings.AppSettings["dataPath"];

            List<UserSystemRoleCard> authorizedUserSystemRoleCards = new List<UserSystemRoleCard>();

            using (SystemRoleCardBusinessLogic systemRoleCardBusinessLogic = new SystemRoleCardBusinessLogic())
            {
                authorizedUserSystemRoleCards = systemRoleCardBusinessLogic.GetAllByUserAccountID(orderContainerRequest.OperatingUserAccount.UserAccountID,
                        orderContainerRequest.OperatingUserAccount.UserAccountID);
            }

            List<OrderDefintion> orderDefintions = dataLoader.LoadDiscussionStartOrders(ordersDefinitionPath);

            string userOrder = orderContainerRequest.OrderExpression;
            string userOrderCode = orderContainerRequest.OrderCode;


            List<BarChartCardBuilderResponse> executeOrderResults = new List<BarChartCardBuilderResponse>();
            string finalExecuctedQuery = string.Empty; //to hold the final executed query and log it

            MatchingResult result = null;

            if (!string.IsNullOrEmpty(userOrder))
            {
                result = orderMatcher.GetMatchedQuery(userOrder, orderDefintions).FirstOrDefault();
            }
            else
            {
                result = new MatchingResult();
                result.OrderDefinition = new OrderFactory(_env.ContentRootPath + _appSettings.OrdersDefinitionsPath, _env.ContentRootPath + _appSettings.LookupsPath, _env.ContentRootPath + _appSettings.HTMLTemplatesPath).LoadOrderDefinition(userOrderCode);
            }

            if (result != null)
            {
                //Check if the found order is authorized for the current user
                if (authorizedUserSystemRoleCards.FirstOrDefault(c => c.SystemCardCode == result.OrderDefinition.OrderCode) == null)
                {
                    //Not Authorized
                    BarChartCardBuilderResponse defaultAnswerCard = new BarChartCardBuilderResponse();
                    HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

                    defaultAnswerCard.CardHTML = hTMLTemplatesEngine.GetHtmlTemplate("\\CommonControls\\NotAuthorized.html");
                    //Log the execution
                    QueryExecutionTrailBusinessLogic queryExecutionTrailBusinessLogic = new QueryExecutionTrailBusinessLogic();

                    QueryExecutionTrail queryExecutionTrail = new QueryExecutionTrail
                    {
                        UserAccountID = orderContainerRequest.OperatingUserAccount.UserAccountID,
                        CreationDate = DateTime.Now,
                        GeneratedHTML = defaultAnswerCard.CardHTML,
                        IsExecuted = false,
                        UserOrder = orderContainerRequest.OrderExpression,
                        SystemCardCode = result.OrderDefinition.OrderCode,
                        QueryExecutionResultCode = QueryExectionResultCode.UNAUTHORIZED.ToString()
                    };

                    queryExecutionTrailBusinessLogic.Save(queryExecutionTrail, orderContainerRequest.OperatingUserAccount.UserAccountID);

                    //return the result

                    return defaultAnswerCard;
                }
                else
                {
                    //Create the order factory to help in filling the paramters
                    GeneralOrderFactory orderFactory = new OrderFactory(_env.ContentRootPath + _appSettings.OrdersDefinitionsPath, _env.ContentRootPath + _appSettings.LookupsPath, _env.ContentRootPath + _appSettings.HTMLTemplatesPath).GetOrderFactory(result.OrderDefinition);

                    result.OrderDefinition.OrderExpression = userOrder;

                    //Create the result
                    ExecuteOrderResult executeOrderResult = new ExecuteOrderResult();
                    //it is success as initial
                    executeOrderResult.IsSuccess = true;

                    executeOrderResult.ErrorMessages = new List<string>();
                    if (string.IsNullOrEmpty(orderContainerRequest.ParentOrderExpression))
                    {
                        //filling in the paramters from the user order
                        foreach (var parm in orderFactory.FillInOrderParamters(result.OrderDefinition))
                        {
                            if (!parm.GeneratedOrderParameter.IsReady && parm.IsRequired)
                            {
                                //If one of the required paramters is not found, then execution is failed
                                executeOrderResult.ErrorMessages.Add(parm.Code + " Not Found");
                                executeOrderResult.IsSuccess = false;
                            }
                        }
                    }
                    else
                    {
                        //filling in the paramters from the user order
                        foreach (var parm in orderFactory.FillInOrderParamters(result.OrderDefinition, orderContainerRequest.ParentOrderExpression, encryptionKey))
                        {
                            if ((parm.GeneratedOrderParameter == null || !parm.GeneratedOrderParameter.IsReady) && parm.IsRequired)
                            {
                                //If one of the required paramters is not found, then execution is failed
                                executeOrderResult.ErrorMessages.Add(parm.Code + " Not Found");
                                executeOrderResult.IsSuccess = false;
                            }
                        }
                    }

                    string helpingExpressionsHTML = "<h6 onclick='executeSubOrder(\"{ORDER_ID}\",\"{SUB_ORDER_CODE}\");' class=\"btn btn-xs btn-secondary rounded-pill m-2 mt-0 mb-0\">{HELP_EXPRESSION}</h6>";
                    string sendEmailHTML = "<h6 onclick='convertDivToImage(\"{ORDER_ID}\");' class=\"btn btn-xs btn-secondary rounded-pill m-2 mt-0 mb-0\">أرسل بالبريد الإلكتروني</h6>";
                    string executeOrderContainer = string.Empty;// "<div class=\"d-flex\" >\r\n\r\n                    <div class=\"alert alert-info ko\">\r\n                       {OUTPUT}\r\n                    </div>\r\n\r\n                </div>";

                    //Read the general template for any order execution result
                    StreamReader streamReader = new StreamReader(_env.ContentRootPath + _appSettings.HTMLTemplatesPath + "\\Enquiries\\OrderExecutionResult.html");
                    executeOrderContainer = streamReader.ReadToEnd();
                    streamReader.Close();
                    BarChartCardBuilderResponse cardBuilderResponse = new BarChartCardBuilderResponse();
                    if (executeOrderResult.IsSuccess)
                    {
                        CardBuilderRequest cardBuilderRequest = new CardBuilderRequest();

                        cardBuilderRequest.OperatingUserAccount = orderContainerRequest.OperatingUserAccount;
                        cardBuilderRequest.OrderExpression = orderContainerRequest.OrderExpression;

                        cardBuilderRequest.CommonRequestMessage = "";
                        cardBuilderRequest.FiltersData = new List<CardFilter>();

                        cardBuilderRequest.CardCode = result.OrderDefinition.OrderCode;

                        //copy the parameters
                        if (result.OrderDefinition.OrderParameters != null)
                        {
                            foreach (var generatedParm in result.OrderDefinition.OrderParameters)
                            {
                                if (generatedParm.GeneratedOrderParameter != null && generatedParm.GeneratedOrderParameter.IsReady)
                                {
                                    cardBuilderRequest.FiltersData.Add(
                                        new CardFilter
                                        {
                                            FilterCode = generatedParm.Code,
                                            FilterValue = generatedParm.GeneratedOrderParameter.ParameterValue.ToString()
                                        });
                                }
                            }
                        }
                        if (cardBuilderRequest != null)
                        {
                            HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

                            HTMLBuilderResponse hTMLBuilderResponse = hTMLTemplatesEngine.BuildHTMLByCode(cardBuilderRequest);

                            cardBuilderResponse = hTMLBuilderResponse.BarChartCardBuilderResponse;

                            finalExecuctedQuery = hTMLBuilderResponse.GeneratedQueryStatement;
                        }

                        //Fill in the next order HTML
                        foreach (var nextOrder in result.OrderDefinition.NextOrdersCodes)
                        {
                            if (nextOrder != "SEND_EMAIL")
                            {
                                OrderDefintion orderDefintion = new OrderFactory(_env.ContentRootPath + _appSettings.OrdersDefinitionsPath, _env.ContentRootPath + _appSettings.LookupsPath, _env.ContentRootPath + _appSettings.HTMLTemplatesPath).LoadOrderDefinition(nextOrder);

                                if (orderDefintion != null)
                                {
                                    foreach (var helpingExpression in orderDefintion.NextOrderHelpingExpression)
                                    {
                                        executeOrderResult.NextOrdersHTML += helpingExpressionsHTML.Replace("{HELP_EXPRESSION}", helpingExpression)
                                            .Replace("{SUB_ORDER_CODE}", orderDefintion.OrderCode).Replace("{ORDER_ID}", cardBuilderResponse.OrderId);
                                    }
                                }
                            }
                            else
                            {
                                executeOrderResult.NextOrdersHTML += sendEmailHTML.Replace("{ORDER_ID}", cardBuilderResponse.OrderId);
                            }
                        }
                        cardBuilderResponse.CardHTML += "<div class='m-2 d-flex'>" + executeOrderResult.NextOrdersHTML + "</div>";

                        //if (string.IsNullOrEmpty(executeOrderResult.NextOrdersHTML))
                        //{//clear next order div
                        //    executeOrderResult.HTML = executeOrderResult.HTML.Replace("{NEXT_ORDERS}", "");
                        //}
                        ////add the executed order details(encrypted)
                    }

                    executeOrderResults.Add(cardBuilderResponse);
                }
            }

            if (executeOrderResults.Count > 0)
            {
                //QueryExecutionTrailBusinessLogic queryExecutionTrailBusinessLogic = new QueryExecutionTrailBusinessLogic();

                //QueryExecutionTrail queryExecutionTrail = new QueryExecutionTrail
                //{
                //    UserAccountID = orderContainerRequest.OperatingUserAccount.UserAccountID,
                //    CreationDate = DateTime.Now,
                //    GeneratedHTML = executeOrderResults[0].CardHTML,
                //    GeneratedSQL = finalExecuctedQuery,
                //    IsExecuted = true,
                //    UserOrder = orderContainerRequest.OrderExpression,
                //    SystemCardCode = result.OrderDefinition.OrderCode,
                //    QueryExecutionResultCode = QueryExectionResultCode.SUCCESS.ToString()
                //};

                //queryExecutionTrailBusinessLogic.Save(queryExecutionTrail, orderContainerRequest.OperatingUserAccount.UserAccountID);

                return executeOrderResults[0];
            }
            else
            {
                //order is not matching any defined one
                //create a default answer and return it
                BarChartCardBuilderResponse defaultAnswerCard = new BarChartCardBuilderResponse();
                HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

                defaultAnswerCard.CardHTML = hTMLTemplatesEngine.GetHtmlTemplate("\\Enquiries\\NoOrderFound.html");

                QueryExecutionTrailBusinessLogic queryExecutionTrailBusinessLogic = new QueryExecutionTrailBusinessLogic();

                QueryExecutionTrail queryExecutionTrail = new QueryExecutionTrail
                {
                    UserAccountID = orderContainerRequest.OperatingUserAccount.UserAccountID,
                    CreationDate = DateTime.Now,
                    GeneratedHTML = defaultAnswerCard.CardHTML,
                    IsExecuted = false,
                    UserOrder = orderContainerRequest.OrderExpression,
                    QueryExecutionResultCode = QueryExectionResultCode.NOT_FOUND.ToString()
                };

                queryExecutionTrailBusinessLogic.Save(queryExecutionTrail, orderContainerRequest.OperatingUserAccount.UserAccountID);

                return defaultAnswerCard;

            }
        }

        public string MatchOrder(OrderContainerRequest orderContainerRequest)
        {
            DataLoader dataLoader = new DataLoader();
            OrderMatcher orderMatcher = new OrderMatcher(_env.ContentRootPath + _appSettings.EngineSettingPath, _env.ContentRootPath + _appSettings.OrdersDefinitionsPath);
            string ordersDefinitionPath = _env.ContentRootPath + _appSettings.DataPath;// ConfigurationSettings.AppSettings["dataPath"];

            List<OrderDefintion> orderDefintions = dataLoader.LoadDiscussionStartOrders(ordersDefinitionPath);

            string order = orderContainerRequest.OrderExpression;


            //Console.WriteLine("check the system and give me the details of he procedure number 11/2023 on the land number 123 in qqq");
            string resultString = string.Empty;
            string helpingExpressionsHTML = "<h6 onclick='copyToUSerExpression(this);' class='btn btn-xs btn-primary rounded-pill m-2 mt-0 mb-0'>{HELP_EXPRESSION}</h6>";
            foreach (MatchingResult result in orderMatcher.GetMatchedQuery(order, orderDefintions, 3))
            {
                if (result.OrderDefinition != null)
                {
                    foreach (string helpingExpression in result.OrderDefinition.HelpingExpression)
                    {
                        resultString += helpingExpressionsHTML.Replace("{HELP_EXPRESSION}", helpingExpression);
                    }
                }
            }

            return JsonConvert.SerializeObject(resultString); ;
        }
    }
}