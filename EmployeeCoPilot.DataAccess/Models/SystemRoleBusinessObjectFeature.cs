using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class SystemRoleBusinessObjectFeature : BaseEntity
    {
        public SystemRoleBusinessObjectFeature() : base() { }
        public int SystemRoleBusinessObjectFeatureID { get; set; }

        public int SystemRoleID { get; set; }

        public int BusinessObjectFeatureID { get; set; }

        public override bool IsNew => SystemRoleBusinessObjectFeatureID == 0;

        public override int GetIdentity()
        {
            return SystemRoleBusinessObjectFeatureID;
        }
    }
}
