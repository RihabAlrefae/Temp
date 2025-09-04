using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class SystemRoleCard : BaseEntity
    {
        public SystemRoleCard() : base() { }
        public int SystemRoleCardID { get; set; }

        public int SystemCardID { get; set; }

        public int SystemRoleID { get; set; }

        public override bool IsNew => SystemRoleCardID == 0;

        public override int GetIdentity()
        {
            return SystemRoleCardID;
        }
    }

    public class UserSystemRoleCard : BaseEntity
    {
        public UserSystemRoleCard() : base() { }

        public string SystemCardCode { get; set; }

        public int SystemCardID { get; set; }

        

        public override int GetIdentity()
        {
            throw new NotImplementedException();
        }
    }
}
