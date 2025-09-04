using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessRequirementDomain : BaseEntity
    {
        public BusinessRequirementDomain() : base() { }
        public int BusinessRequirementDomainID { get; set; }

        public int BusinessRequirementID { get; set; }

        public int DomainID { get; set; }

        public string? Description { get; set; }

        public override bool IsNew => BusinessRequirementDomainID == 0;

        public override int GetIdentity()
        {
            return this.BusinessRequirementDomainID;
        }
    }
}
