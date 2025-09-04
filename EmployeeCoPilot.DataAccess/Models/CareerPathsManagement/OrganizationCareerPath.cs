namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class OrganizationCareerPath : BaseEntity
    {
        public OrganizationCareerPath() : base() { }

        public int OrganizationCareerPathID { get; set; }

        public int OrganizationSectionID { get; set; }
        public string CareerPathNameArabic { get; set; }
        public string CareerPathNameEnglish { get; set; }
        public string? Description { get; set; }

        public override bool IsNew => OrganizationCareerPathID == 0;

        public override int GetIdentity()
        {
            return OrganizationCareerPathID;
        }
    }

}
