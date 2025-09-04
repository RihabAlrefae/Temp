using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessRequirementObjective : BaseEntity
    {
        public BusinessRequirementObjective() : base() { }
        public int BusinessRequirementObjectiveID { get; set; }

        public int BusinessRequirementID { get; set; }

        public int ObjectiveID { get; set; }

        public string? Description { get; set; }

        public override bool IsNew => BusinessRequirementObjectiveID == 0;

        public override int GetIdentity()
        {
            return this.BusinessRequirementObjectiveID;
        }
    }
}
