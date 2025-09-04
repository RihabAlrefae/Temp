namespace EmployeeCoPilot.API.Models
{
    public class Query
    {
        public string Code {  get; set; }

        public string? QueryStatementSource { get; set; }
        public string? BasicQueryStatement { get; set; }

        public List<QueryGroupBy> GroupsBy { get; set; }

        public List<QueryFilter> Filters { get; set; }

        public string DefaultGroupBy {  get; set; }

        public string DefaultChartType { get; set; }

        public bool Horizontal { get; set; }

        public string BarCategoryColumn { get; set; }

        public List<string> BarColumns { get; set; }

        public QueryTargetServer QueryTargetServer { get; set; } = QueryTargetServer.Oracle;
        //public List<ColumnDefinition> ColumnDefinitions { get; set; }

    }

    public enum QueryTargetServer
    {
        Oracle,
        Sql
    }
}
