namespace EmployeeCoPilot.API.Models
{
    public class QueryGroupBy
    {
        public string Code { get; set; }

        public string GroupByStatement { get; set; }

        public List<QueryGroupByAggregation>? Aggregations { get; set; }

        public List<QueryGroupByFilter>? Filters { get; set; }

        public string? DefaultAggregationCode { get; set; }

        public List<QueryGroupBy> SubGroups { get; set; }

        public string OrderByStatement { get; set; }

        
    }
}
