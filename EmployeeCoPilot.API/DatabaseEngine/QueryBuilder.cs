using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.DataAccess.Models;
using Newtonsoft.Json;

namespace EmployeeCoPilot.API.DatabaseEngine
{
    public class DBQueryBuilder
    {
        private readonly AppSettings _appSettings;
        private readonly IWebHostEnvironment _env;

        public DBQueryBuilder(AppSettings appSettings, IWebHostEnvironment env)
        {
            _appSettings = appSettings;
            _env = env;
        }

        public Query ReadQueryConfiguration(string queryCode)
        {
            string queryDefintionsPath = _appSettings.QueryDefinitionsPath;

            StreamReader streamReader = new StreamReader(_env.ContentRootPath + queryDefintionsPath + queryCode + ".json");
            string queryJson = streamReader.ReadToEnd();
            streamReader.Close();

            Query query = JsonConvert.DeserializeObject<Query>(queryJson);

            return query;
        }

        public Dictionary<string, string> ConvertFiltersData(Query query, List<CardFilter> filters)
        {
            Dictionary<string, string> keyValuePairsFilters = new Dictionary<string, string>();

            foreach (CardFilter filter in filters)
            {
                if (filter.FilterCode == "SUB_FILTER_CODE")
                {
                    List<Dictionary<string, object>> subCardFilters = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(filter.FilterValue);

                    //Dictionary<string, string> subKeyValuePairsFilters = new Dictionary<string, string>();

                    //subKeyValuePairsFilters = ConvertFiltersData(query, subCardFilters);
                    for (int i = 0; i < subCardFilters.Count; i++)
                    {
                        foreach (var item in subCardFilters[i])
                        {
                            CardFilter subCardFilter = new CardFilter { FilterCode = item.Key, FilterValue = item.Value.ToString() };

                            AddToKeyValuePairFilters(subCardFilter, query.Filters.FirstOrDefault(f => f.Code == item.Key), keyValuePairsFilters);
                        }
                    }
                }
                else
                {
                    QueryFilter queryFilter = query.Filters.FirstOrDefault((f => f.Code == filter.FilterCode));

                    AddToKeyValuePairFilters(filter, queryFilter, keyValuePairsFilters);

                }
            }

            return keyValuePairsFilters;
        }

        private void AddToKeyValuePairFilters(CardFilter filter, QueryFilter queryFilter, Dictionary<string, string> keyValuePairsFilters)
        {
            if (queryFilter != null)
            {
                switch (queryFilter.FilterConfiguration.Type)
                {
                    case FilterType.Date:
                        string toDate = DateTime.Now.ToString("yyyy-MM-dd");
                        int days = 0;
                        //it means main order
                        if (int.TryParse(filter.FilterValue, out days))
                        {
                            string fromDate = DateTime.Now.AddDays(-1 * int.Parse(filter.FilterValue)).ToString("yyyy-MM-dd");
                            if (days == 1)
                            {
                                //it is jsut yesterday
                                toDate = fromDate;
                            }
                            keyValuePairsFilters.Add(filter.FilterCode, string.Format(" TRUNC(TO_DATE('{0}', 'YYYY-MM-DD')) AND TRUNC(TO_DATE('{1}', 'YYYY-MM-DD'))", fromDate, toDate));
                        }
                        else
                        {
                            //it means sub order
                            keyValuePairsFilters.Add(filter.FilterCode, filter.FilterValue);
                        }
                        break;
                    case FilterType.ConstantValue:
                        keyValuePairsFilters.Add(filter.FilterCode, filter.FilterValue.Replace("[VALUE]", filter.FilterValue));
                        break;
                    case FilterType.PlaceHolder:
                        keyValuePairsFilters.Add(filter.FilterCode, filter.FilterValue);
                        break;
                    default:
                        break;
                }
            }
        }

        private string ConstructFilterValue(CardFilter filter, QueryFilter queryFilter)
        {
            if (queryFilter != null)
            {
                switch (queryFilter.FilterConfiguration.Type)
                {
                    case FilterType.Date:
                        string toDate = DateTime.Now.ToString("yyyy-MM-dd");
                        int days = 0;
                        //it means main order
                        if (int.TryParse(filter.FilterValue, out days))
                        {
                            string fromDate = DateTime.Now.AddDays(-1 * int.Parse(filter.FilterValue)).ToString("yyyy-MM-dd");
                            if (days == 1)
                            {
                                //it is jsut yesterday
                                toDate = fromDate;
                            }
                            return string.Format(" TRUNC(TO_DATE('{0}', 'YYYY-MM-DD')) AND TRUNC(TO_DATE('{1}', 'YYYY-MM-DD'))", fromDate, toDate);
                        }
                        else
                        {
                            //it means sub order
                            return filter.FilterValue;
                        }
                        break;
                    case FilterType.ConstantValue:
                        return filter.FilterValue;
                        break;
                    default:
                        break;
                }
            }

            return string.Empty;
        }

        public string BuildQueryStatement(QueryChartUIBuilderRequest queryChartUIBuilder, List<CardFilter> appliedFilters)
        {
            Query query = this.ReadQueryConfiguration(queryChartUIBuilder.QueryCode);

            string queryStatement = string.Empty; ;


            if (!string.IsNullOrEmpty(query.QueryStatementSource))
            {
                StreamReader streamReader = new StreamReader(_env.ContentRootPath + _appSettings.QueryStatementsPath + query.QueryStatementSource);
                queryStatement = streamReader.ReadToEnd().ToUpper();
                streamReader.Close();
            }
            else if (!string.IsNullOrEmpty(query.BasicQueryStatement))
            {
                queryStatement = query.BasicQueryStatement;
            }

            //Convert the requested card filters to filter data dictionary
            queryChartUIBuilder.FiltersData = ConvertFiltersData(query, queryChartUIBuilder.Filters);
            //Prepare for the filters
            List<QueryFilter> requiredFilters = query.Filters.Where(f => f.FilterConfiguration.IsRequired == true).ToList();
            string whereClause = string.Empty;

            if (queryChartUIBuilder.FiltersData == null)
            {
                queryChartUIBuilder.FiltersData = new Dictionary<string, string>();
            }

            //loop on each required filter and grap the value from the user input or else add it with the default value
            foreach (QueryFilter filter in requiredFilters)
            {
                if (filter.FilterConfiguration.Type == FilterType.PlaceHolder)
                {
                    if (queryChartUIBuilder.FiltersData.ContainsKey(filter.Code))
                    {
                        if (filter.DisplayConfiguration != null)
                        {
                            if (queryChartUIBuilder.FiltersData[filter.Code].TrimStart().TrimEnd() != filter.DisplayConfiguration.DataIgnoreValue)
                            {
                                queryStatement = queryStatement.Replace(filter.PlaceHolder, queryChartUIBuilder.FiltersData[filter.Code]);
                                appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = queryChartUIBuilder.FiltersData[filter.Code] });
                            }
                            else
                            {
                                queryStatement = queryStatement.Replace(filter.PlaceHolder, filter.FilterConfiguration.DefaultValue);
                                appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = filter.FilterConfiguration.DefaultValue });
                            }
                        }
                        else
                        {
                            queryStatement = queryStatement.Replace(filter.PlaceHolder, queryChartUIBuilder.FiltersData[filter.Code]);
                            appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = queryChartUIBuilder.FiltersData[filter.Code] });
                        }
                    }
                    else
                    {
                        queryStatement = queryStatement.Replace(filter.PlaceHolder, filter.FilterConfiguration.DefaultValue);
                        appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = filter.FilterConfiguration.DefaultValue });
                    }
                }
                else
                {
                    if (queryChartUIBuilder.FiltersData.ContainsKey(filter.Code))
                    {
                        if (filter.DisplayConfiguration != null)
                        {
                            if (queryChartUIBuilder.FiltersData[filter.Code].TrimStart().TrimEnd() != filter.DisplayConfiguration.DataIgnoreValue)
                            {
                                whereClause += filter.FilterStatement.Replace("[VALUE]", queryChartUIBuilder.FiltersData[filter.Code]);
                                appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = queryChartUIBuilder.FiltersData[filter.Code] });
                            }
                        }
                        else
                        {
                            whereClause += filter.FilterStatement.Replace("[VALUE]", queryChartUIBuilder.FiltersData[filter.Code]);
                            appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = queryChartUIBuilder.FiltersData[filter.Code] });
                        }


                        if (!string.IsNullOrEmpty(filter.PlaceHolder))
                        {
                            if (queryChartUIBuilder.Filters.FirstOrDefault(f => f.FilterCode == "SUB_FILTER_CODE") != null)
                            {
                                //it is coming as sub card
                                List<Dictionary<string, object>> subCardFilters = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(queryChartUIBuilder.Filters.FirstOrDefault(f => f.FilterCode == "SUB_FILTER_CODE").FilterValue);

                                for (int i = 0; i < subCardFilters.Count; i++)
                                {
                                    foreach (var item in subCardFilters[i])
                                    {
                                        if (item.Key == filter.Code &&
                                            (filter.DisplayConfiguration == null || item.Value != filter.DisplayConfiguration.DataIgnoreValue))
                                        {
                                            queryStatement = queryStatement.Replace(filter.PlaceHolder, item.Value.ToString());
                                            appliedFilters.Add(new CardFilter { FilterCode = item.Key, FilterValue = item.Value.ToString() });
                                        }
                                    }
                                }
                            }
                            else
                            {
                                queryStatement = queryStatement.Replace(filter.PlaceHolder, queryChartUIBuilder.Filters.FirstOrDefault(f => f.FilterCode == filter.Code).FilterValue);
                                appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = queryChartUIBuilder.Filters.FirstOrDefault(f => f.FilterCode == filter.Code).FilterValue });
                            }
                        }
                    }
                    else
                    {
                        if (filter.FilterConfiguration.DefaultValue != "NULL")
                        {
                            CardFilter cardFilter = new CardFilter { FilterCode = filter.Code, FilterValue = filter.FilterConfiguration.DefaultValue };

                            string filterValue = ConstructFilterValue(cardFilter, filter);

                            whereClause += filter.FilterStatement.Replace("[VALUE]", filterValue);
                            appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = filterValue });
                        }
                    }
                }
            }
            //Now we need to add the extra filter given by the user
            foreach (var userFilter in queryChartUIBuilder.FiltersData)
            {
                if (requiredFilters.FirstOrDefault(f => f.Code == userFilter.Key) == null)
                {
                    //it is not required, then grap it from the query definition
                    QueryFilter userFilterDef = query.Filters.FirstOrDefault(f => f.Code == userFilter.Key);

                    if (userFilterDef != null)
                    {
                        if (userFilterDef.DisplayConfiguration != null)
                        {
                            if (userFilterDef.DisplayConfiguration.DataIgnoreValue != userFilter.Value.TrimStart().TrimEnd())
                            {
                                whereClause += userFilterDef.FilterStatement.Replace("[VALUE]", userFilter.Value);
                                appliedFilters.Add(new CardFilter { FilterCode = userFilter.Key, FilterValue = userFilter.Value });
                            }
                        }
                        else
                        {
                            whereClause += userFilterDef.FilterStatement.Replace("[VALUE]", userFilter.Value);
                            appliedFilters.Add(new CardFilter { FilterCode = userFilter.Key, FilterValue = userFilter.Value });
                        }
                    }
                }
            }

            queryStatement = queryStatement.Replace("[WHERE_CLAUSE]", whereClause);

            //check for the group by
            string groupByStatement = string.Empty;
            if (queryStatement.ToLower().IndexOf("group by") == -1 && !string.IsNullOrEmpty(query.DefaultGroupBy))
            {
                groupByStatement += " GROUP BY ";
            }

            if (!string.IsNullOrEmpty(queryChartUIBuilder.GroupByCode))
            {
                QueryGroupBy queryGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == queryChartUIBuilder.GroupByCode);

                if (queryGroupBy != null)
                {
                    groupByStatement += " " + queryGroupBy.GroupByStatement;

                    string orderByStatement = queryGroupBy.OrderByStatement;//Default order by

                    QueryGroupByAggregation queryGroupByAggregation = string.IsNullOrEmpty(queryChartUIBuilder.AggByCode) ?
                        queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryGroupBy.DefaultAggregationCode) : queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryChartUIBuilder.AggByCode);

                    //check if there is specific order by for the selected aggregation
                    if (!string.IsNullOrEmpty(queryGroupByAggregation.OrderByStatement))
                    {
                        orderByStatement = queryGroupByAggregation.OrderByStatement;
                    }
                    groupByStatement += " ORDER BY " + orderByStatement;

                    queryStatement = queryStatement.Replace("[GROUP_BY_SELECT_STATEMENT]", queryGroupBy.GroupByStatement);
                    queryStatement = queryStatement.Replace("[GROUP_BY_AGG_STATEMENT]", string.IsNullOrEmpty(queryChartUIBuilder.AggByCode) ?
                        queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryGroupBy.DefaultAggregationCode).Statement : queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryChartUIBuilder.AggByCode).Statement);
                }
            }
            else if (!string.IsNullOrEmpty(query.DefaultGroupBy))
            {
                QueryGroupBy queryGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == query.DefaultGroupBy);

                if (queryGroupBy != null)
                {
                    groupByStatement += " " + queryGroupBy.GroupByStatement;

                    string orderByStatement = queryGroupBy.OrderByStatement;//Default order by

                    QueryGroupByAggregation queryGroupByAggregation = string.IsNullOrEmpty(queryChartUIBuilder.AggByCode) ?
                        queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryGroupBy.DefaultAggregationCode) : queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryChartUIBuilder.AggByCode);

                    //check if there is specific order by for the selected aggregation
                    if (!string.IsNullOrEmpty(queryGroupByAggregation.OrderByStatement))
                    {
                        orderByStatement = queryGroupByAggregation.OrderByStatement;
                    }
                    groupByStatement += " ORDER BY " + orderByStatement;


                    queryStatement = queryStatement.Replace("[GROUP_BY_SELECT_STATEMENT]", queryGroupBy.GroupByStatement);
                    queryStatement = queryStatement.Replace("[GROUP_BY_AGG_STATEMENT]", string.IsNullOrEmpty(queryChartUIBuilder.AggByCode) ?
                        queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryGroupBy.DefaultAggregationCode).Statement : queryGroupBy.Aggregations.FirstOrDefault(a => a.Code == queryChartUIBuilder.AggByCode).Statement);
                }
            }

            queryStatement = queryStatement.Replace("[GROUP_BY]", groupByStatement);

            //Add the group by filters
            string currentGroupBy = queryChartUIBuilder.GroupByCode;
            if (string.IsNullOrEmpty(currentGroupBy))
            {
                currentGroupBy = query.DefaultGroupBy;
            }

            if (query.GroupsBy != null)
            {
                foreach (QueryGroupBy queryGroup in query.GroupsBy)
                {
                    if (queryGroup.Filters != null)
                    {
                        foreach (QueryGroupByFilter queryGroupByFilter in queryGroup.Filters)
                        {
                            if (currentGroupBy == queryGroup.Code)
                            {
                                //this group by needs to be turned on
                                queryStatement = queryStatement.Replace(queryGroupByFilter.PlaceHolder, queryGroupByFilter.OnValue);
                            }
                            else
                            {
                                queryStatement = queryStatement.Replace(queryGroupByFilter.PlaceHolder, queryGroupByFilter.OffValue);
                            }
                        }
                    }
                }
            }

            return queryStatement;

        }


    }
}
