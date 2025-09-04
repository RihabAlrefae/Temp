using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessFeature : BaseEntity
    {
        public BusinessFeature() : base() { }
        public int BusinessFeatureID { get; set; }

        public string BusinessFeatureCode { get; set; }

        public string Name { get; set; }

        public override bool IsNew => BusinessFeatureID == 0;

        public override int GetIdentity()
        {
            return BusinessFeatureID;
        }
    }
}
