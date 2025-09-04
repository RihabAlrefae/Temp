using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessObjectFeature : BaseEntity
    {
        public BusinessObjectFeature() : base() { }
        public int BusinessObjectFeatureID { get; set; }

        public int BusinessObjectID { get; set; }

        public int BusinessFeatureID { get; set; }

        public override bool IsNew => BusinessObjectFeatureID == 0;

        public override int GetIdentity()
        {
            return BusinessObjectFeatureID;
        }
    }
}
