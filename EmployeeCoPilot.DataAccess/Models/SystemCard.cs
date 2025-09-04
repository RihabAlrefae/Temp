using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public partial class SystemCard : BaseEntity
    {
        public SystemCard() : base() { }
        public int SystemCardID { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string HTMLPath { get; set; }

        public string QueryCode { get; set; }

        public bool IsActive { get; set; }

        public override bool IsNew => SystemCardID == 0;

        public override int GetIdentity()
        {
            return SystemCardID;
        }
    }
}
