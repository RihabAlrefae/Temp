using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class SystemRole : BaseEntity
    {
        public int SystemRoleID { get; set; }
        public string Name { get; set; }

        public override bool IsNew => SystemRoleID == 0;
        public override int GetIdentity() => SystemRoleID;
    }
}
