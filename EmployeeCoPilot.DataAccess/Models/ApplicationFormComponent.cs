using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class ApplicationFormComponent : BaseEntity
    {
        public ApplicationFormComponent() : base() { }

        public int ApplicationFormComponentID { get; set; }

        public int ApplicationFormID { get; set; }

        public string ComponentUniqueID { get; set; }

        public string InitializationURL { get; set; }

        public string? InitializationParameters { get; set; }

        public string? EditHTML { get; set; }

        public string? ReadOnlyHTML { get; set; }

        public override bool IsNew => ApplicationFormComponentID == 0;

        public override int GetIdentity()
        {
            return ApplicationFormComponentID;
        }
    }
}
