using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class OrganizationSection : BaseEntity
    {
        public OrganizationSection() : base() { }

        public int OrganizationSectionID { get; set; }

        public int OrganizationDepartmentID { get; set; }
        public string SectionNameArabic { get; set; }
        public string SectionNameEnglish { get; set; }
        public string? Description { get; set; }
        public int ManagerUserID { get; set; }

        public override bool IsNew => OrganizationSectionID == 0;

        [NotMapped]
        public List<OrganizationCareerPath> CareerPaths { get; set; } = new List<OrganizationCareerPath>();
        public override int GetIdentity()
        {
            return OrganizationSectionID;
        }
    }

}
