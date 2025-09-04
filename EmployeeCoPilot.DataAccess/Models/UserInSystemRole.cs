using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public partial class UserInSystemRole : BaseEntity
    {
        public UserInSystemRole() : base() { }
        public int UserInSystemRoleID { get; set; }

        public int UserAccountID { get; set; }

        public int SystemRoleID { get; set; }

        public override bool IsNew => UserInSystemRoleID == 0;

        public override int GetIdentity()
        {
            return UserInSystemRoleID;
        }
    }
}
