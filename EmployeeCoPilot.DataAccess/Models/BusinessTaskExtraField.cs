using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessTaskExtraField : BaseEntity
    {
        public BusinessTaskExtraField() : base() { }
        public int BusinessTaskExtraFieldID { get; set; }

        public int BusinessTaskID { get; set; }
        public string FieldTitle { get; set; }

        public string FieldValue { get; set; }

        public int DisplayOrder { get; set; }

        public override bool IsNew => BusinessTaskExtraFieldID == 0;

        public override int GetIdentity()
        {
            return this.BusinessTaskExtraFieldID;
        }
    }
}
