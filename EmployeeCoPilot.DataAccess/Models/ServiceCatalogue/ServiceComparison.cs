namespace EmployeeCoPilot.DataAccess.Models.ServiceCatalogue
{
    public class ServiceComparison : BaseEntity
    {
        public int ServiceComparisonID { get; set; }
        public int WorkflowInstanceID { get; set; }
        public int ServiceCatalogueItemID { get; set; }
        public string PropertyName { get; set; }
        public string Action { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime ComparisonDate { get; set; }
        public override bool IsNew => ServiceComparisonID == 0;
        public override int GetIdentity() => ServiceComparisonID;
    }
}
