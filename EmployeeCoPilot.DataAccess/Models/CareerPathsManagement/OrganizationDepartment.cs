using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class OrganizationDepartment : BaseEntity
    {
        public OrganizationDepartment() : base() { }

        public int OrganizationDepartmentID { get; set; }

        public int OrganizationSectorID { get; set; }
        public string DepartmentNameArabic { get; set; }
        public string DepartmentNameEnglish { get; set; }
        public string? Description { get; set; }
        public int ManagerUserID { get; set; }

        public override bool IsNew => OrganizationDepartmentID == 0;
        [NotMapped]
        public List<OrganizationSection> Sections { get; set; } = new List<OrganizationSection>();
        public override int GetIdentity()
        {
            return OrganizationDepartmentID;
        }
    }

}
