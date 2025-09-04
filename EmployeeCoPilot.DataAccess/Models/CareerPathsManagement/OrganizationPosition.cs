namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class OrganizationPosition : BaseEntity
    {
        public OrganizationPosition() : base() { }

        public int OrganizationPositionID { get; set; }

        public int OrganizationCareerPathID { get; set; }

        public string PositionTitleArabic { get; set; }
        public string PositionTitleEnglish { get; set; }

        public string? JobCode { get; set; }
        public string? Description { get; set; }

        public int JobGrade { get; set; }

        public string QualificationArabic { get; set; }
        public string QualificationEnglish { get; set; }

        public int ExperienceYears { get; set; }

        public override bool IsNew => OrganizationPositionID == 0;

        public override int GetIdentity()
        {
            return OrganizationPositionID;
        }
    }

}
