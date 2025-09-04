using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessRequirementReason : BaseEntity
    {
        public BusinessRequirementReason() : base() { }
        public int BusinessRequirementReasonID { get; set; }

        public int BusinessRequirementID { get; set; }

        public int ReasonID { get; set; }

        public string? Description { get; set; }

        public override bool IsNew => BusinessRequirementReasonID == 0;

        public override int GetIdentity()
        {
            return this.BusinessRequirementReasonID;
        }
    }
}
