using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class OrganizationSector : BaseEntity
    {
        public OrganizationSector() : base() { }

        public int OrganizationSectorID { get; set; }

        public string SectorNameArabic { get; set; }
        public string SectorNameEnglish { get; set; }
        public string? Description { get; set; }
        public int ManagerUserID { get; set; }

        public override bool IsNew => OrganizationSectorID == 0;
        [NotMapped]
        public List<OrganizationDepartment> Departments { get; set; } = new List<OrganizationDepartment>();
        public override int GetIdentity()
        {
            return OrganizationSectorID;
        }
    }

}
