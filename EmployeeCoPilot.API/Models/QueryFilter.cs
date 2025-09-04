namespace EmployeeCoPilot.API.Models
{
    public class QueryFilter
    {
        public string Code { get; set; }

        public string FilterStatement { get; set; }

        public List<string> JoinStatements { get; set; }

        public QueryFilterConfiguration FilterConfiguration { get; set; }

        public DisplayConfiguration? DisplayConfiguration { get; set; }

        public string WhereClause { get; set; }

        public string? PlaceHolder { get; set; }
    }
}
