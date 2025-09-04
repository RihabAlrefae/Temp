using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public partial class UserAccount : BaseEntity
    {
        public UserAccount() : base() { }
        public int UserAccountID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public int SectorID { get; set; }
        public int? DepartmentID { get; set; }
        public int? SectionID { get; set; }
        [NotMapped]
        public string Language { get; set; } = "ar";
        public bool IsActive { get; set; }

        public override bool IsNew => UserAccountID == 0;

        public override int GetIdentity()
        {
            return this.UserAccountID;
        }
    }

    public partial class VW_USER_PROFILE_ROLES : BaseEntity
    {
        [Key]
        public int UserInSystemRoleID { get; set; }
        public int UserAccountID { get; set; }
        public string  RoleName { get; set; }
        public override int GetIdentity()
        {
            return this.UserAccountID;
        }
    }
}
