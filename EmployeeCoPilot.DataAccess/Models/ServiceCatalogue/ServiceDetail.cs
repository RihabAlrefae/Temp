namespace EmployeeCoPilot.DataAccess.Models.ServiceCatalogue
{
    public class ServiceDetail : BaseEntity
    {
        public int ServiceDetailID { get; set; }
        public int ServiceCatalogueItemID { get; set; }
        public int? ServiceDetailTypeID { get; set; }
        public string? Note { get; set; }
        public override bool IsNew => ServiceDetailID == 0;
        public string DetailTypeCode { get; set; }
        public string? ServiceDetailDescriptionArabic { get; set; }
        public string? ServiceDetailDescriptionEnglish { get; set; }
        public override int GetIdentity()
        {
            return this.ServiceDetailID;
        }
    }
}
