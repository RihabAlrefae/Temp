using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessObject : BaseEntity
    {
        public BusinessObject() : base() { }
        public int BusinessObjectID { get; set; }

        public string BusinessObjectCode { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public bool RequiresAuthentication { get; set; }

        public override bool IsNew => BusinessObjectID == 0;

        public override int GetIdentity()
        {
            return BusinessObjectID;
        }
    }


    public class UserBusinessObjects
    {
        [Key]
        public string BusinessObjectCode { get; set; }
    }
}
