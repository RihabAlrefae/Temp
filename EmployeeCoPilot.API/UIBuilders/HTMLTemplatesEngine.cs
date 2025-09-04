using EmployeeCoPilot.API.DatabaseEngine;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCopilotEngine;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeCoPilot.API.UIBuilders
{
    public class HTMLTemplatesEngine
    {
        private readonly AppSettings _appSettings;
        private readonly IWebHostEnvironment _env;
        private readonly CacheService _cacheService;

        string data_holder = "data-holder";
        string data_repeater = "data-repeater";
        string data_attribute = "data-attribute";
        string data_format = "data-format";
        string data_resource = "data-resource";
        string data_card_filters = "data-card-filters";
        string data_card_decision = "data-card-decision";
        string data_attr_true = "true";
        string data_side_groupby = "data-side-groupby";
        string data_filters_div = "data-filters-div";
        string data_group_by_buttons = "data-group-by-buttons";
        string data_agg_by_buttons = "data-agg-by-buttons";
        string data_fields_modal_div = "data-fields-modal-div";
        string data_fields_div = "data-fields-div";
        string data_side_group_by_and_filter = "data-side-group-by-and-filter";
        string data_card_filters_summary = "data-card-filters-summary";

        public HTMLTemplatesEngine(IOptions<AppSettings> appSettings, IWebHostEnvironment env, CacheService cacheService)
        {
            _appSettings = appSettings.Value;
            _env = env;
            _cacheService = cacheService;
        }

        public HTMLTemplatesEngine(AppSettings appSettings, IWebHostEnvironment env, CacheService cacheService)
        {
            _appSettings = appSettings;
            _env = env;
            _cacheService = cacheService;
        }



        public string GetWorkspaces()
        {
            string htmlTemplatesPath = _appSettings.HTMLTemplatesPath;

            StreamReader streamReader = new StreamReader(_env.ContentRootPath + htmlTemplatesPath + "Workspaces\\WorkspacesList" + ".html");
            string html = streamReader.ReadToEnd();
            streamReader.Close();

            return html;
        }

        public string GetWorkspaceByCode(string workspaceCode)
        {
            string htmlTemplatesPath = _appSettings.HTMLTemplatesPath;

            StreamReader streamReader = new StreamReader(_env.ContentRootPath + htmlTemplatesPath + "Workspaces\\" + workspaceCode + ".html");
            string html = streamReader.ReadToEnd();
            streamReader.Close();

            return html;
        }

        public string GetHtmlTemplate(string htmlTemplatePath)
        {
            string htmlTemplatesPath = _appSettings.HTMLTemplatesPath;

            StreamReader streamReader = new StreamReader(_env.ContentRootPath + htmlTemplatesPath + htmlTemplatePath);
            string html = streamReader.ReadToEnd();
            streamReader.Close();

            return html;
        }

        private string ConvertToSimplifiedText(double number)
        {
            if (number >= 1_000_000_000)
            {
                return (number / 1_000_000_000).ToString("0.#") + "B";
            }
            else if (number >= 1_000_000)
            {
                return (number / 1_000_000).ToString("0.#") + "M";
            }
            else if (number >= 1_000)
            {
                return (number / 1_000).ToString("0.#") + "k";
            }
            else
            {
                return number.ToString();
            }
        }

        private List<FilterLookupStaticValue> GetLookupValues(string lookupKey, List<FiltersLookup> allLookups, QueryTargetServer queryTargetServer, int operatingUserAccountId)
        {
            FiltersLookup filtersLookup = allLookups.FirstOrDefault(l => l.Key == lookupKey);

            if (filtersLookup != null)
            {
                if (filtersLookup.Type == FiltersLookupType.Static)
                {
                    return filtersLookup.StaticValues;
                }
                else if (filtersLookup.Type == FiltersLookupType.DataSource)
                {
                    StreamReader streamReader = new StreamReader(_env.ContentRootPath + _appSettings.LookupStatementsPath + filtersLookup.SelectDataSource);
                    string queryStatement = streamReader.ReadToEnd().ToUpper();
                    streamReader.Close();

                    QueryExecuter queryExecuter = new QueryExecuter(_cacheService);

                    DataTable dataTable = queryExecuter.ExecuteQuery(queryStatement, queryTargetServer, operatingUserAccountId);
                    if (dataTable != null)
                    {
                        List<FilterLookupStaticValue> filterLookupStaticValues = new List<FilterLookupStaticValue>();

                        foreach (DataRow row in dataTable.Rows)
                        {
                            filterLookupStaticValues.Add(new FilterLookupStaticValue
                            {
                                Id = row["id"].ToString(),
                                DisplayValue = row["DisplayValue"].ToString(),
                                DisplaySubValue = row["DisplaySubValue"].ToString()
                            });
                        }

                        return filterLookupStaticValues;
                    }
                    else
                    {
                        return new List<FilterLookupStaticValue>();
                    }

                }
                else if(filtersLookup.Type == FiltersLookupType.Cache)
                {
                    var lookupManager = new LookupManager(_cacheService);
                    var lookupData = lookupManager.GetAllByLookupCode(filtersLookup.CacheKeySource!);
                    if (lookupData != null)
                    {
                        List<FilterLookupStaticValue> filterLookupStaticValues = new List<FilterLookupStaticValue>();

                        foreach (var lookupObj in lookupData)
                        {
                            filterLookupStaticValues.Add(new FilterLookupStaticValue
                            {
                                Id = lookupObj.Value.ToString(),
                                DisplayValue = lookupObj.Text.ToString(),
                                DisplaySubValue = ""
                            });
                        }

                        return filterLookupStaticValues;
                    }
                    else
                    {
                        return new List<FilterLookupStaticValue>();
                    }
                }
            }
            else
            {
                return new List<FilterLookupStaticValue>();
            }

            return new List<FilterLookupStaticValue>();
        }

        private List<FiltersLookup> GetAllLookups()
        {
            string cardsDefinitionsPath = _appSettings.CardsDefinitionPath;

            string filtersLookupsPath = _env.ContentRootPath + cardsDefinitionsPath + "FiltersLookups.json";

            StreamReader streamReader = new StreamReader(filtersLookupsPath);

            string filtersLookupJSON = streamReader.ReadToEnd();

            streamReader.Close();

            List<FiltersLookup> filtersLookups = JsonConvert.DeserializeObject<List<FiltersLookup>>(filtersLookupJSON);

            return filtersLookups;
        }

        private List<LabelResource> GetLabelResources()
        {
            if (_cacheService.GetCachedValue<List<LabelResource>>(CacheServiceHelper.CachedConstants.LABEL_RESOURCES) == null)
            {
                //Not found
                string cardsDefinitionPath = _appSettings.CardsDefinitionPath;

                string cardsDefintionPath = _env.ContentRootPath + cardsDefinitionPath + "LabelResources.json";

                StreamReader streamReader = new StreamReader(cardsDefintionPath);

                string cardsDefinitionJSON = streamReader.ReadToEnd();

                streamReader.Close();

                List<LabelResource> labelResources = JsonConvert.DeserializeObject<List<LabelResource>>(cardsDefinitionJSON);

                _cacheService.SetCachedValue(CacheServiceHelper.CachedConstants.LABEL_RESOURCES,
                            labelResources, new TimeSpan(365, 0, 0, 0));

            }

            return _cacheService.GetCachedValue<List<LabelResource>>(CacheServiceHelper.CachedConstants.LABEL_RESOURCES);
        }

        public string GetLabelValue(string key)
        {
            LabelResource labelResource = GetLabelResources().FirstOrDefault(f => f.Key == key);

            if (labelResource == null)
            {

                return key;
            }
            else
            {
                return labelResource.Value;
            }
        }

        public string BindHTMLData(string html, object data, int dataIndex = 0)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);

            DataTable dataTable = (DataTable)data;

            HtmlNodeCollection dataElements = doc.DocumentNode.SelectNodes($"//*[@{data_holder}='{data_attr_true}']");

            if (dataElements != null)
            {
                foreach (HtmlNode node in dataElements)
                {
                    string fieldName = string.Empty;
                    string value = string.Empty;
                    string dataFormat = string.Empty;

                    //check if it has data-resouce

                    if (node.Attributes[data_resource] != null)
                    {
                        node.InnerHtml = node.InnerHtml.Replace("@DisplayedData", GetLabelValue(node.Attributes[data_resource].Value));
                    }

                    if (data.GetType() == typeof(DataTable))
                    {
                        //case1 : one row, it is not a UI Repeater
                        if (node.Attributes["data-repeater"] == null || node.Attributes["data-repeater"].Value == "false")
                        {
                            if (node.Attributes[data_attribute] != null)
                                fieldName = node.Attributes[data_attribute].Value;

                            value = string.Empty;
                            if (dataTable.Columns.Contains(fieldName))
                            {
                                try
                                {
                                    value = ((DataTable)data).Rows[dataIndex][fieldName].ToString();
                                }
                                catch
                                {
                                    value = "-";
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                double number = 0;

                                if (double.TryParse(value, out number))
                                {
                                    dataFormat = string.Empty;

                                    if (node.Attributes[data_format] != null && !string.IsNullOrEmpty(node.Attributes[data_format].Value))
                                    {
                                        dataFormat = node.Attributes[data_format].Value;
                                    }
                                    switch (dataFormat)
                                    {
                                        case "Currency":
                                            value = number.ToString("N0");
                                            break;
                                        case "Text":
                                            value = number.ToString();
                                            break;
                                        default:
                                            value = ConvertToSimplifiedText(number);
                                            break;
                                    }
                                    //if (dataFormat != "Text")
                                    //{
                                    //    value = ConvertToSimplifiedText(number);
                                    //}
                                }
                            }

                            //check for data-card-filter
                            if (node.Attributes[data_card_filters] != null && ((DataTable)data).Rows.Count > 0)
                            {
                                string dataCardFilters = node.Attributes[data_card_filters].Value;

                                foreach (DataColumn columnName in dataTable.Columns)
                                {
                                    value = ((DataTable)data).Rows[dataIndex][columnName.ColumnName].ToString();

                                    dataCardFilters = dataCardFilters.Replace("@" + columnName, value);
                                }

                                node.Attributes[data_card_filters].Value = dataCardFilters;
                            }

                            //check for data-card-decision
                            if (node.Attributes[data_card_decision] != null)
                            {
                                string decisionCode = node.Attributes[data_card_decision].Value.Split('_')[0];
                                DecisionDefinition decisionDefinition = GetDecisionDefinitionByCode(decisionCode);

                                if (decisionDefinition != null)
                                {
                                    string decisionHTML = ExecuteDecision(decisionDefinition, (DataTable)data);

                                    node.InnerHtml = decisionHTML;
                                }
                            }
                        }
                        else
                        {
                            //get the html of the data repeater
                            HtmlNode dataRepeater = doc.DocumentNode.SelectSingleNode($"//*[@{data_repeater}='{data_attr_true}']");
                            string generatedHTML = string.Empty;
                            if (dataRepeater != null)
                            {
                                string repeaterHTMLTemplate = dataRepeater.InnerHtml;
                                int currentRowIndex = 0;

                                foreach (DataRow row in dataTable.Rows)
                                {
                                    generatedHTML = string.Concat(generatedHTML, BindHTMLData(repeaterHTMLTemplate, data, dataIndex: currentRowIndex++));
                                    //generatedHTML += BindHTMLData(repeaterHTMLTemplate, data, dataIndex: currentRowIndex++);
                                }

                                dataRepeater.InnerHtml = generatedHTML;
                            }
                        }
                    }

                    node.InnerHtml = node.InnerHtml.Replace("@DisplayedData", value);
                    node.InnerHtml = node.InnerHtml.Replace("@FieldName", GetLabelValue(fieldName));
                    node.InnerHtml = node.InnerHtml.Replace("@RowIndex", (dataIndex + 1).ToString());
                    node.InnerHtml = node.InnerHtml.Replace("@UID", Guid.NewGuid().ToString().Replace("-", ""));

                    if (dataFormat == "Currency")
                    {
                        if (Convert.ToDouble(value) < 0)
                        {
                            if (node.Attributes["class"] != null)
                            {
                                node.Attributes["class"].Value =
                                    node.Attributes["class"].Value.Replace("text-gray", "").Replace("text-white", "");
                                node.Attributes["class"].Value = node.Attributes["class"].Value + " text-danger";
                            }
                        }
                    }

                    if (node.Attributes["data-card"] != null)
                        node.Attributes["data-card"].Value = node.Attributes["data-card"].Value.Replace("@RecordIndex", (dataIndex + 1).ToString() + Guid.NewGuid().ToString().Replace("-", ""));

                    if (node.Attributes["id"] != null)
                    {
                        node.Attributes["id"].Value = node.Attributes["id"].Value.Replace("@UID", Guid.NewGuid().ToString().Replace("-", ""));
                        node.Attributes["id"].Value = node.Attributes["id"].Value.Replace("@RecordIndex", (dataIndex + 1).ToString() + Guid.NewGuid().ToString().Replace("-", ""));
                    }



                    foreach (var att in node.Attributes)
                    {
                        if (att.Value.IndexOf("@DisplayedData") != -1)
                        {
                            att.Value = att.Value.Replace("@DisplayedData", value);
                            att.Value = att.Value.Replace("@FieldName", GetLabelValue(fieldName));
                        }
                    }
                }
            }

            return doc.DocumentNode.InnerHtml;

        }

        //public string BindHTMLData(string html, object data, int dataIndex = 0)
        //{
        //    HtmlDocument doc = new HtmlDocument();
        //    doc.LoadHtml(html);

        //    DataTable dataTable = (DataTable)data;

        //    HtmlNodeCollection dataElements = doc.DocumentNode.SelectNodes($"//*[@{data_holder}='{data_attr_true}']");

        //    if (dataElements != null)
        //    {
        //        foreach (HtmlNode node in dataElements)
        //        {
        //            // If it's a single item (not a repeater)
        //            if (node.Attributes[data_repeater] == null || node.Attributes[data_repeater].Value == "false")
        //            {
        //                // Call a dedicated method for single-item binding
        //                // Pass the current node and the specific row for this context
        //                BindSingleHtmlItem(node, dataTable.Rows[dataIndex], dataIndex, dataTable);
        //            }
        //            else // It is a UI Repeater
        //            {
        //                // This is the part that will be parallelized
        //                HtmlNode dataRepeater = doc.DocumentNode.SelectSingleNode($"//*[@{data_repeater}='{data_attr_true}']");
        //                if (dataRepeater != null)
        //                {
        //                    string repeaterHTMLTemplate = dataRepeater.InnerHtml;
        //                    dataRepeater.InnerHtml = string.Empty; // Clear for rebuilding

        //                    // Use a ConcurrentBag to collect results from parallel tasks
        //                    // or a StringBuilder with locks if order is critical and you're appending
        //                    // For ordered output, collect fragments and then join.
        //                    List<string> generatedHtmlFragments = new List<string>(); // Use List and then sort/join if order matters

        //                    // Define chunk size
        //                    int chunkSize = 1000; // Process 1000 records per parallel task

        //                    // Chunk the DataTable and process in parallel
        //                    Parallel.ForEach(Chunk(dataTable, chunkSize), (chunkOfRows, loopState, chunkIndex) =>
        //                    {
        //                        StringBuilder chunkHtmlBuilder = new StringBuilder();
        //                        int currentItemIndexInChunk = 0; // Index within this chunk

        //                        foreach (DataRow row in chunkOfRows)
        //                        {
        //                            // IMPORTANT: Each row/item needs its own HtmlDocument to avoid thread-safety issues
        //                            HtmlDocument tempItemDoc = new HtmlDocument();
        //                            tempItemDoc.LoadHtml(repeaterHTMLTemplate); // Load the template for one item

        //                            // Find the root data-holder element within this single item's template
        //                            HtmlNode itemRootNode = tempItemDoc.DocumentNode.SelectSingleNode($"//*[@{data_holder}='{data_attr_true}']");

        //                            if (itemRootNode != null)
        //                            {
        //                                // Bind data for this single item
        //                                // The index passed here is relative to the original DataTable
        //                               var populatedNode = BindSingleHtmlItem(itemRootNode, row, (int)chunkIndex * chunkSize + currentItemIndexInChunk, dataTable);
        //                            }
        //                            chunkHtmlBuilder.Append(tempItemDoc.DocumentNode.InnerHtml);
        //                            currentItemIndexInChunk++;
        //                        }

        //                        // Add the generated HTML for this chunk to the main list
        //                        // Use a lock if adding to a non-thread-safe collection like List<string>
        //                        lock (generatedHtmlFragments)
        //                        {
        //                            generatedHtmlFragments.Add(chunkHtmlBuilder.ToString());
        //                        }
        //                    });

        //                    // Reconstruct the repeater's HTML from the fragments
        //                    // If order matters, you'd need to ensure fragments are added in order (e.g., by index)
        //                    dataRepeater.InnerHtml = string.Join("", generatedHtmlFragments);
        //                }
        //            }
        //        }
        //    }
        //    return doc.DocumentNode.InnerHtml;
        //}


        // New helper method to bind data for a single HTML item
        // This extracts the single-item binding logic from the original BindHTMLData
        private void BindSingleHtmlItem(HtmlNode node, DataRow row, int rowIndex, DataTable fullDataTable)
        {
            string fieldName = string.Empty;
            string value = string.Empty;
            string dataFormat = string.Empty;

            // check if it has data-resouce
            if (node.Attributes[data_resource] != null)
            {
                node.InnerHtml = node.InnerHtml.Replace("@DisplayedData", GetLabelValue(node.Attributes[data_resource].Value));
            }

            // --- Data binding for a single row ---
            if (node.Attributes[data_attribute] != null)
                fieldName = node.Attributes[data_attribute].Value;

            value = string.Empty;
            if (fullDataTable.Columns.Contains(fieldName)) // Check against fullDataTable columns
            {
                try
                {
                    value = row[fieldName].ToString(); // Use the passed row
                }
                catch
                {
                    value = "-";
                }
            }

            if (!string.IsNullOrWhiteSpace(value))
            {
                double number = 0;
                if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out number))
                {
                    dataFormat = string.Empty;
                    if (node.Attributes[data_format] != null && !string.IsNullOrEmpty(node.Attributes[data_format].Value))
                    {
                        dataFormat = node.Attributes[data_format].Value;
                    }
                    switch (dataFormat)
                    {
                        case "Currency":
                            value = number.ToString("N0", CultureInfo.InvariantCulture);
                            break;
                        case "Text":
                            value = number.ToString(CultureInfo.InvariantCulture);
                            break;
                        default:
                            value = ConvertToSimplifiedText(number);
                            break;
                    }
                }
            }

            // check for data-card-filter
            if (node.Attributes[data_card_filters] != null) // No need for row count check here
            {
                string dataCardFilters = node.Attributes[data_card_filters].Value;
                foreach (DataColumn columnName in fullDataTable.Columns) // Iterate fullDataTable columns
                {
                    dataCardFilters = dataCardFilters.Replace("@" + columnName.ColumnName, row[columnName.ColumnName].ToString());
                }
                node.Attributes[data_card_filters].Value = dataCardFilters;
            }

            // check for data-card-decision
            if (node.Attributes[data_card_decision] != null)
            {
                string decisionCode = node.Attributes[data_card_decision].Value.Split('_')[0];
                DecisionDefinition decisionDefinition = GetDecisionDefinitionByCode(decisionCode);
                if (decisionDefinition != null)
                {
                    string decisionHTML = ExecuteDecision(decisionDefinition, fullDataTable); // Pass fullDataTable if decision needs global context
                    node.InnerHtml = decisionHTML;
                }
            }

            // General replacements for placeholders in InnerHtml
            node.InnerHtml = node.InnerHtml.Replace("@DisplayedData", value);
            node.InnerHtml = node.InnerHtml.Replace("@FieldName", GetLabelValue(fieldName));
            node.InnerHtml = node.InnerHtml.Replace("@RowIndex", (rowIndex + 1).ToString()); // Use the passed rowIndex
            node.InnerHtml = node.InnerHtml.Replace("@UID", Guid.NewGuid().ToString().Replace("-", ""));

            // Conditional styling for Currency
            if (dataFormat == "Currency")
            {
                double parsedValue;
                if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedValue))
                {
                    if (parsedValue < 0)
                    {
                        if (node.Attributes["class"] != null)
                        {
                            node.Attributes["class"].Value = node.Attributes["class"].Value.Replace("text-gray", "").Replace("text-white", "");
                            node.Attributes["class"].Value = node.Attributes["class"].Value + " text-danger";
                        }
                    }
                }
            }

            // Attribute-specific replacements
            if (node.Attributes["data-card"] != null)
                node.Attributes["data-card"].Value = node.Attributes["data-card"].Value.Replace("@RecordIndex", (rowIndex + 1).ToString() + Guid.NewGuid().ToString().Replace("-", ""));

            if (node.Attributes["id"] != null)
            {
                node.Attributes["id"].Value = node.Attributes["id"].Value.Replace("@UID", Guid.NewGuid().ToString().Replace("-", ""));
                node.Attributes["id"].Value = node.Attributes["id"].Value.Replace("@RecordIndex", (rowIndex + 1).ToString() + Guid.NewGuid().ToString().Replace("-", ""));
            }

            // General attribute value replacements
            foreach (var att in node.Attributes)
            {
                if (att.Value.Contains("@DisplayedData"))
                {
                    att.Value = att.Value.Replace("@DisplayedData", value);
                    att.Value = att.Value.Replace("@FieldName", GetLabelValue(fieldName));
                }
            }
        }

        private IEnumerable<IEnumerable<DataRow>> Chunk(DataTable table, int chunkSize)
        {
            int count = 0;
            List<DataRow> chunk = new List<DataRow>(chunkSize); // Pre-allocate capacity for efficiency

            foreach (DataRow row in table.Rows)
            {
                chunk.Add(row);
                count++;
                if (count == chunkSize)
                {
                    yield return chunk;
                    chunk = new List<DataRow>(chunkSize); // Start a new chunk
                    count = 0;
                }
            }

            // Return any remaining rows as the last chunk
            if (chunk.Count > 0)
            {
                yield return chunk;
            }
        }


        private string ExecuteDecision(DecisionDefinition decisionDefinition, DataTable dataTable)
        {
            string className = decisionDefinition.DecisionAssembly; // Fully qualified class name
            string methodName = decisionDefinition.DecisionMethod; // Method name to call

            // Load the current assembly
            Assembly assembly = Assembly.GetExecutingAssembly();

            // Get the type of the class
            Type type = assembly.GetType(className);
            if (type == null)
            {
                return string.Empty;
            }

            // Create an instance of the class
            object instance = Activator.CreateInstance(type, _appSettings, _env, _cacheService);
            if (instance == null)
            {
                return string.Empty;
            }

            // Get the method
            MethodInfo method = type.GetMethod(methodName);
            if (method == null)
            {
                return string.Empty;
            }

            //// Check if the method accepts a DataTable parameter
            //ParameterInfo[] parameters = method.GetParameters();
            //if (parameters.Length != 1 || parameters[0].ParameterType != typeof(DataTable))
            //{
            //    return string.Empty;
            //}

            // Call the method
            try
            {
                object result = method.Invoke(instance, new object[] { decisionDefinition, dataTable });
                return result.ToString();
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        public string GetCardHTMLByCode(CardDefinition cardDefinition)
        {
            string html = string.Empty;
            //Get the cards Difinitions

            if (cardDefinition != null)
            {
                html = this.GetHtmlTemplate(cardDefinition.CardHTMLTemplatePath);
            }

            return html;

        }

        private CardDefinition GetCardDefinitionByCode(string cardCode)
        {
            string cardsDefinitionPath = _appSettings.CardsDefinitionPath;

            string cardsDefintionPath = _env.ContentRootPath + cardsDefinitionPath + "CardsDefinition.json";

            StreamReader streamReader = new StreamReader(cardsDefintionPath);

            string cardsDefinitionJSON = streamReader.ReadToEnd();

            streamReader.Close();

            List<CardDefinition> cardsDefinitions = JsonConvert.DeserializeObject<List<CardDefinition>>(cardsDefinitionJSON);

            //Get the request card

            CardDefinition cardDefinition = cardsDefinitions.FirstOrDefault(a => a.CardCode == cardCode);

            return cardDefinition;
        }

        private DecisionDefinition GetDecisionDefinitionByCode(string decisionCode)
        {
            string decisionsDefinitionPath = _appSettings.CardsDefinitionPath;

            string decisionsDefintionPath = _env.ContentRootPath + decisionsDefinitionPath + "DecisionsDefinition.json";

            StreamReader streamReader = new StreamReader(decisionsDefintionPath);

            string cardsDefinitionJSON = streamReader.ReadToEnd();

            streamReader.Close();

            List<DecisionDefinition> cardsDefinitions = JsonConvert.DeserializeObject<List<DecisionDefinition>>(cardsDefinitionJSON);

            //Get the request card

            DecisionDefinition decisionDefinition = cardsDefinitions.FirstOrDefault(a => a.DecisionCode == decisionCode);

            return decisionDefinition;
        }

        public HTMLBuilderResponse BuildHTMLByCode(CardBuilderRequest cardBuilderRequest)
        {
            HTMLBuilderResponse hTMLBuilderResponse = new HTMLBuilderResponse();

            DBQueryBuilder queryBuilder = new DBQueryBuilder(_appSettings, _env);
            Guid guid = Guid.NewGuid();
            string orderId = guid.ToString().Replace("-", "");
            List<Dictionary<string, object>> subCardFilters = new List<Dictionary<string, object>>();

            BarChartCardBuilderResponse barChartCardBuilderResponse = new BarChartCardBuilderResponse();

            CardDefinition cardDefinition = GetCardDefinitionByCode(cardBuilderRequest.CardCode.Split('_')[0]);

            Query query = queryBuilder.ReadQueryConfiguration(cardDefinition.QueryCode);

            string html = GetCardHTMLByCode(cardDefinition);

            QueryChartUIBuilderRequest queryChartUIBuilder = new QueryChartUIBuilderRequest();

            //Check if the this is for refresh
            if (!string.IsNullOrEmpty(cardBuilderRequest.OrderDefinition))
            {
                //first decrypt the parent order
                string orderFiltersJson = new EncrypterEngine().DecryptString(cardBuilderRequest.OrderDefinition, _appSettings.EncryptionKey);

                OrderQueryFilter parentOrderDefintion = JsonConvert.DeserializeObject<OrderQueryFilter>(orderFiltersJson);

                if (cardBuilderRequest.FiltersData == null)
                    cardBuilderRequest.FiltersData = new List<CardFilter>();



                if (cardBuilderRequest.FiltersData.FirstOrDefault(f => f.FilterCode == "SUB_FILTER_CODE") != null)
                {
                    //Get the filters coming with the card
                    subCardFilters =
                           JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(cardBuilderRequest.FiltersData.FirstOrDefault(f => f.FilterCode == "SUB_FILTER_CODE").FilterValue);
                }

                foreach (var filterData in parentOrderDefintion.Filters)
                {
                    //check if the previous filters should be bypassed because new value is coming from the card subfilters
                    bool filterIsFound = false;

                    if (subCardFilters.Count() > 0)
                    {
                        foreach (var subCardFilter in subCardFilters)
                        {
                            if (subCardFilter.ContainsKey(filterData.Key))
                            {
                                filterIsFound = true;
                                break;
                            }
                        }
                    }

                    if (!filterIsFound) // no subfilter or new value is coming
                    {
                        if (query.Filters.FirstOrDefault(f => f.Code == filterData.Key).DisplayConfiguration != null)
                        {
                            string ignoreValue = query.Filters.FirstOrDefault(f => f.Code == filterData.Key).DisplayConfiguration.DataIgnoreValue;

                            if (filterData.Value.TrimStart().TrimEnd() != ignoreValue)
                            {
                                cardBuilderRequest.FiltersData.Add(new CardFilter
                                {
                                    FilterCode = filterData.Key,
                                    FilterValue = filterData.Value
                                });
                            }
                        }
                        else
                        {
                            cardBuilderRequest.FiltersData.Add(new CardFilter
                            {
                                FilterCode = filterData.Key,
                                FilterValue = filterData.Value
                            });
                        }
                    }
                }
            }

            if (html != string.Empty)
            {
                List<LabelResource> labelResources = GetLabelResources();
                //TODO: Lookups we have to get it from our lookup (SQL)
                List<FiltersLookup> filtersLookups = this.GetAllLookups();
                queryChartUIBuilder.QueryCode = cardDefinition.QueryCode;
                queryChartUIBuilder.Filters = cardBuilderRequest.FiltersData;
                queryChartUIBuilder.GroupByCode = cardBuilderRequest.GroupByCode;
                queryChartUIBuilder.AggByCode = cardBuilderRequest.AggByCode;


                List<CardFilter> appliedFilters = new List<CardFilter>();

                string queryStatement = queryBuilder.BuildQueryStatement(queryChartUIBuilder, appliedFilters);

                hTMLBuilderResponse.GeneratedQueryStatement = queryStatement;

                QueryExecuter queryExecuter = new QueryExecuter(_cacheService);

                DataTable dataTable = queryExecuter.ExecuteQuery(queryStatement, query.QueryTargetServer, cardBuilderRequest.OperatingUserAccount.UserAccountID);

                html = BindHTMLData(html, dataTable);

                //Build the chart data
                if (query.DefaultChartType == "bar" ||
                    query.DefaultChartType == "stackedBar")
                {
                    barChartCardBuilderResponse.ChartSeries = new List<BarChartSeriesData>();
                    barChartCardBuilderResponse.Stacked = query.DefaultChartType == "stackedBar";
                    barChartCardBuilderResponse.Horizontal = query.Horizontal;
                    int maxColumnCount = dataTable.Columns.Count;

                    if (query.DefaultChartType == "bar")
                        maxColumnCount = 2;

                    for (int i = 1; i < maxColumnCount; i++)
                    {
                        if (query.BarColumns == null || query.BarColumns.Count == 0 || query.BarColumns.FirstOrDefault(a => a == dataTable.Columns[i].ColumnName) != null)
                        {
                            BarChartSeriesData barChartSeriesData = new BarChartSeriesData();
                            barChartSeriesData.Name = GetLabelValue(dataTable.Columns[i].ColumnName);

                            barChartCardBuilderResponse.ChartSeries.Add(barChartSeriesData);
                            barChartSeriesData.Data = new List<float>();

                            foreach (DataRow row in dataTable.Rows)
                            {
                                barChartSeriesData.Data.Add(float.Parse(row[i].ToString()));
                            }
                        }
                    }

                    barChartCardBuilderResponse.Categories = new List<string>();

                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (!string.IsNullOrEmpty(query.BarCategoryColumn))
                        {
                            barChartCardBuilderResponse.Categories.Add(row[query.BarCategoryColumn].ToString());
                        }
                        else
                        {
                            barChartCardBuilderResponse.Categories.Add(row[0].ToString());
                        }
                    }
                }

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);

                //Build the side by off canvas
                HtmlNode dataSideGroupByAndFilterNode = doc.DocumentNode.SelectSingleNode($"//*[@{data_side_group_by_and_filter}='{data_attr_true}']");

                if (dataSideGroupByAndFilterNode != null)
                {
                    string dataSideGroupByAndFilterHTML = GetHtmlTemplate("\\CommonControls\\SideCardFilterAndGroupBy.html");

                    dataSideGroupByAndFilterNode.InnerHtml = dataSideGroupByAndFilterHTML;
                }


                //Build the group by, Aggregations & Filters bar

                //group by
                if (query.GroupsBy != null && query.GroupsBy.Count > 0)
                {
                    HtmlNodeCollection dataSideGroupByElements = doc.DocumentNode.SelectNodes($"//*[@{data_side_groupby}='{data_attr_true}']");

                    if (dataSideGroupByElements != null)
                    {
                        //load the side group by html
                        string sideGroupByHTML = GetHtmlTemplate("\\CommonControls\\SideGroupByControl.html");
                        string groupByButtonHTML = GetHtmlTemplate("\\CommonControls\\GroupByButton.html");
                        string aggByButtonHTML = GetHtmlTemplate("\\CommonControls\\AggByButton.html");

                        foreach (var dataSideGroupByElement in dataSideGroupByElements)
                        {
                            HtmlDocument sideGroupByDoc = new HtmlDocument();
                            sideGroupByDoc.LoadHtml(sideGroupByHTML);

                            HtmlNode groupByButton = sideGroupByDoc.DocumentNode.SelectSingleNode($"//*[@{data_group_by_buttons}='{data_attr_true}']");

                            if (groupByButton != null)
                            {
                                foreach (QueryGroupBy queryGroupBy in query.GroupsBy)
                                {
                                    bool selected = queryGroupBy.Code == cardBuilderRequest.GroupByCode ? true : (queryGroupBy.Code == query.DefaultGroupBy && string.IsNullOrEmpty(cardBuilderRequest.GroupByCode)) ? true : false;

                                    groupByButton.InnerHtml += groupByButtonHTML.Replace("[GROUP_BY_CODE]", queryGroupBy.Code).Replace("[GROUP_BY_NAME]", GetLabelValue(queryGroupBy.Code)).Replace("[SELECTED_CLASS]", selected == true ? "bg-primary" : "bg-secondary");
                                }

                                //Check for the selected group by

                                if (!string.IsNullOrEmpty(cardBuilderRequest.GroupByCode) || !string.IsNullOrEmpty(query.DefaultGroupBy))
                                {
                                    QueryGroupBy selectedGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == cardBuilderRequest.GroupByCode);

                                    if (selectedGroupBy == null)
                                    {
                                        selectedGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == query.DefaultGroupBy);
                                    }

                                    HtmlNode aggByButton = sideGroupByDoc.DocumentNode.SelectSingleNode($"//*[@{data_agg_by_buttons}='{data_attr_true}']");

                                    if (aggByButton != null)
                                    {
                                        foreach (QueryGroupByAggregation queryGroupByAgg in selectedGroupBy.Aggregations)
                                        {
                                            bool selected = queryGroupByAgg.Code == cardBuilderRequest.AggByCode ? true : (queryGroupByAgg.Code == selectedGroupBy.DefaultAggregationCode && string.IsNullOrEmpty(cardBuilderRequest.AggByCode)) ? true : false;

                                            aggByButton.InnerHtml += aggByButtonHTML.Replace("[AGG_BY_CODE]", queryGroupByAgg.Code).Replace("[AGG_BY_NAME]", GetLabelValue(queryGroupByAgg.Code)).Replace("[SELECTED_CLASS]", selected == true ? "bg-primary" : "bg-secondary");
                                        }
                                    }
                                }

                            }

                            dataSideGroupByElement.InnerHtml = sideGroupByDoc.DocumentNode.InnerHtml;
                        }
                    }
                }


                //Build the data filters div

                HtmlNodeCollection dataFilterDivElements = doc.DocumentNode.SelectNodes($"//*[@{data_filters_div}='{data_attr_true}']");

                if (dataFilterDivElements != null)
                {
                    string dataFiltersDivHTML = GetHtmlTemplate("\\CommonControls\\SideDataFiltersDiv.html");
                    string dataFilterTextBoxHTML = GetHtmlTemplate("\\CommonControls\\DataFilterTextBoxControl.html");
                    string dateFilterControlHTML = GetHtmlTemplate("\\CommonControls\\DateFilterControl.html");
                    string dropDownListFilterControlHTML = GetHtmlTemplate("\\CommonControls\\DropDownListFilterControl.html");
                    string dropDownListOptionHTML = GetHtmlTemplate("\\CommonControls\\DropDownListOption.html");

                    //check if we should hide some filters from the user
                    List<string> filtersToHide = new List<string>();

                    if (!string.IsNullOrWhiteSpace(cardBuilderRequest.FiltersToHide))
                    {
                        filtersToHide = cardBuilderRequest.FiltersToHide.Trim('[', ']', ' ').Replace("'", "").Split(',').ToList();
                    }

                    foreach (var dataFilterDivElement in dataFilterDivElements)
                    {
                        HtmlDocument dataFiledsDivDoc = new HtmlDocument();
                        dataFiledsDivDoc.LoadHtml(dataFiltersDivHTML);

                        HtmlNode dataFiledsModelDiv = dataFiledsDivDoc.DocumentNode.SelectSingleNode($"//*[@{data_fields_div}='{data_attr_true}']");

                        foreach (QueryFilter queryFilter in query.Filters.Where(q => q.DisplayConfiguration != null && q.DisplayConfiguration.IsDisplayed == true))
                        {
                            if (filtersToHide.IndexOf(queryFilter.Code) == -1)
                            {
                                string filterValue = string.Empty;

                                if (subCardFilters.Count() > 0)
                                {
                                    foreach (var subCardFilter in subCardFilters)
                                    {
                                        if (subCardFilter.ContainsKey(queryFilter.Code))
                                        {
                                            filterValue = subCardFilter[queryFilter.Code].ToString();
                                            break;
                                        }
                                    }
                                }
                               
                                if (queryFilter.DisplayConfiguration.FilterType != null)
                                {
                                    switch (queryFilter.DisplayConfiguration.FilterType)
                                    {
                                        case FilterFieldType.Text:
                                            dataFiledsModelDiv.InnerHtml += dataFilterTextBoxHTML.Replace("[DISPLAY_NAME]", GetLabelValue(queryFilter.DisplayConfiguration.DisplayName))
                                    .Replace("@FILTER_CODE", queryFilter.Code)
                                    .Replace("[FILTER_CURRENT_VALUE]", string.IsNullOrEmpty(filterValue) ? queryFilter.FilterConfiguration.IsRequired ? queryFilter.FilterConfiguration.DefaultValue : filterValue : filterValue)//show the default value of the filter is required
                                    .Replace("[DEFAULT_VALUE]", queryFilter.FilterConfiguration.DefaultValue);
                                            break;
                                        case FilterFieldType.DropDownList:
                                            //get the lookup value
                                            List<FilterLookupStaticValue> lookupStaticValues =
                                                this.GetLookupValues(queryFilter.DisplayConfiguration.LookupKey, filtersLookups, query.QueryTargetServer, cardBuilderRequest.OperatingUserAccount.UserAccountID);
                                            string optionHTML = string.Empty;
                                            foreach (var lookupStaticValue in lookupStaticValues)
                                            {
                                                optionHTML += dropDownListOptionHTML.Replace("[DISPLAY_VALUE]", lookupStaticValue.DisplayValue)
                                                    .Replace("[DISPLAY_SUB_VALUE]", lookupStaticValue.DisplaySubValue)
                                                    .Replace("[OPTION_ID]", lookupStaticValue.Id);
                                            }

                                            dataFiledsModelDiv.InnerHtml += dropDownListFilterControlHTML.Replace("[DISPLAY_NAME]", GetLabelValue(queryFilter.DisplayConfiguration.DisplayName))
                                   .Replace("@FILTER_CODE", queryFilter.Code)
                                   .Replace("[FILTER_CURRENT_VALUE]", filterValue)
                                   .Replace("[DEFAULT_VALUE]", queryFilter.FilterConfiguration.DefaultValue)
                                   .Replace("[OPTIONS_VALUES]", optionHTML);

                                            break;
                                        case FilterFieldType.Date:
                                            string fromDate = string.Empty;
                                            string toDate = string.Empty;

                                            if (appliedFilters.FirstOrDefault(f => f.FilterCode == queryFilter.Code) != null)
                                            {
                                                string pattern = @"TO_DATE\('(?<date>\d{4}-\d{2}-\d{2})', 'YYYY-MM-DD'\)";

                                                // Find matches
                                                MatchCollection matches = Regex.Matches(appliedFilters.FirstOrDefault(f => f.FilterCode == queryFilter.Code).FilterValue, pattern);

                                                if (matches.Count >= 2)
                                                {
                                                    fromDate = matches[0].Groups["date"].Value; // Extracts the first date
                                                    toDate = matches[1].Groups["date"].Value;   // Extracts the second date
                                                }
                                            }

                                            dataFiledsModelDiv.InnerHtml += dateFilterControlHTML.Replace("[DISPLAY_NAME]", GetLabelValue(queryFilter.DisplayConfiguration.DisplayName))
                           .Replace("@FILTER_CODE", queryFilter.Code)
                           .Replace("[FILTER_CURRENT_VALUE_FROM]", fromDate)
                           .Replace("[FILTER_CURRENT_VALUE_TO]", toDate)
                           .Replace("[DEFAULT_VALUE]", queryFilter.FilterConfiguration.DefaultValue)
                           .Replace("[FILTER_CURRENT_VALUE]", "TRUNC(TO_DATE('" + fromDate + "', 'YYYY-MM-DD')) AND TRUNC(TO_DATE('" + toDate + "', 'YYYY-MM-DD'))");

                                            break;
                                    }
                                }

                            }
                        }

                        dataFilterDivElement.InnerHtml = dataFiledsDivDoc.DocumentNode.InnerHtml;
                    }

                }

                //encrypt the order id and order definition

                barChartCardBuilderResponse.OrderId = orderId;

                OrderQueryFilter orderQueryFilter = new OrderQueryFilter();
                orderQueryFilter.Filters = queryChartUIBuilder.FiltersData;

                string filtersData = JsonConvert.SerializeObject(orderQueryFilter, Formatting.Indented);

                string encryptedValue = new EncrypterEngine().EncryptString(filtersData, _appSettings.EncryptionKey);

                //string rootDid = "<div order='@Order' orderId='@OrderId' data-refresh-card='@CardCode_@OrderId' data-card-groupby='[SELECTED_GROUP_BY_CODE]'></div>";
                string rootDid = "<div data-refresh-card='@CardCode_@OrderId' order='@Order' orderId='@OrderId'  data-card-groupby='[SELECTED_GROUP_BY_CODE]'></div>";

                var newRoot = HtmlNode.CreateNode(rootDid);

                foreach (var node in doc.DocumentNode.ChildNodes)
                {
                    // Avoid appending the root itself
                    if (node.NodeType != HtmlNodeType.Element && node.NodeType != HtmlNodeType.Text)
                        continue;

                    newRoot.AppendChild(node.Clone());
                }

                doc.DocumentNode.RemoveAllChildren();
                doc.DocumentNode.AppendChild(newRoot);

                doc.DocumentNode.InnerHtml = doc.DocumentNode.InnerHtml.Replace("@CardCode", queryChartUIBuilder.QueryCode.Substring(queryChartUIBuilder.QueryCode.LastIndexOf("\\") + 1));
                doc.DocumentNode.InnerHtml = doc.DocumentNode.InnerHtml.Replace("@OrderId", orderId);
                doc.DocumentNode.InnerHtml = doc.DocumentNode.InnerHtml.Replace("@Order", encryptedValue);
                doc.DocumentNode.InnerHtml = doc.DocumentNode.InnerHtml.Replace("[SELECTED_GROUP_BY_CODE]", cardBuilderRequest.GroupByCode);

                barChartCardBuilderResponse.CardHTML = doc.DocumentNode.InnerHtml;
                barChartCardBuilderResponse.CardHTML = barChartCardBuilderResponse.CardHTML.Replace("@OrderId", orderId);
                barChartCardBuilderResponse.CardHTML = TranslateHTML(barChartCardBuilderResponse.CardHTML);


                //Assign the chart data is any

            }

            hTMLBuilderResponse.BarChartCardBuilderResponse = barChartCardBuilderResponse;

            //Log the execution of the card

            QueryExecutionTrailBusinessLogic queryExecutionTrailBusinessLogic = new QueryExecutionTrailBusinessLogic();

            QueryExecutionTrail queryExecutionTrail = new QueryExecutionTrail
            {
                UserAccountID = cardBuilderRequest.OperatingUserAccount.UserAccountID,
                CreationDate = DateTime.Now,
                GeneratedHTML = barChartCardBuilderResponse.CardHTML,
                GeneratedSQL = hTMLBuilderResponse.GeneratedQueryStatement,
                IsExecuted = true,
                UserOrder = string.IsNullOrEmpty(cardBuilderRequest.OrderExpression) ? cardBuilderRequest.CardCode : cardBuilderRequest.OrderExpression,
                SystemCardCode = cardDefinition.CardCode,
                QueryExecutionResultCode = QueryExectionResultCode.SUCCESS.ToString()
            };

            queryExecutionTrailBusinessLogic.Save(queryExecutionTrail, cardBuilderRequest.OperatingUserAccount.UserAccountID);

            return hTMLBuilderResponse;

        }

        public string GetAggregationsByGroupByCode(AggregationsByGroupByCodeRequest aggregationsByGroupByCodeRequest)
        {
            string html = string.Empty;

            List<LabelResource> labelResources = GetLabelResources();

            DBQueryBuilder queryBuilder = new DBQueryBuilder(_appSettings, _env);

            Query query = queryBuilder.ReadQueryConfiguration(aggregationsByGroupByCodeRequest.CardCode);

            if (!string.IsNullOrEmpty(aggregationsByGroupByCodeRequest.GroupByCode) && query != null)
            {
                QueryGroupBy selectedGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == aggregationsByGroupByCodeRequest.GroupByCode);

                if (selectedGroupBy == null)
                {
                    selectedGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == query.DefaultGroupBy);
                }
                string aggByButtonHTML = GetHtmlTemplate("\\CommonControls\\AggByButton.html");


                foreach (QueryGroupByAggregation queryGroupByAgg in selectedGroupBy.Aggregations)
                {
                    bool selected = queryGroupByAgg.Code == selectedGroupBy.DefaultAggregationCode ? true : false;

                    html += aggByButtonHTML.Replace("[AGG_BY_CODE]", queryGroupByAgg.Code).Replace("[AGG_BY_NAME]", GetLabelValue(queryGroupByAgg.Code)).Replace("[SELECTED_CLASS]", selected == true ? "bg-primary" : "bg-secondary");
                }
            }
            html = html.Replace("@CardCode", aggregationsByGroupByCodeRequest.CardCode);
            html = html.Replace("@OrderId", aggregationsByGroupByCodeRequest.OrderId);

            return html;
        }

        public string TranslateHTML(string html, string language = "ar")
        {
            string pattern = @"\[@Resources:\s*([\w]+),\s*([\w-]+)\]";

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

        private string GetLabelValue(string resouceFile, string key, string language = "ar", params string[] args)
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
    }
}
