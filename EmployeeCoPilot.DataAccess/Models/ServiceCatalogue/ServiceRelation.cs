namespace EmployeeCoPilot.DataAccess.Models.ServiceCatalogue
{
    public class ServiceRelation : BaseEntity
    {
        public int ServiceRelationID { get; set; }
        public int ServiceCatalogueItemID { get; set; }
        public int? RelatedServiceCatalogueItemID { get; set; }
        public string? Note { get; set; }
        public override bool IsNew => ServiceRelationID == 0;
        public override int GetIdentity()
        {
            return this.ServiceRelationID;
        }
    }
}
