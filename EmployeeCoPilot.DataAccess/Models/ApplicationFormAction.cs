using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class ApplicationFormAction : BaseEntity
    {
        public ApplicationFormAction() : base() { }

        public int ApplicationFormActionID { get; set; }

        public int ApplicationFormID { get; set; }

        public string ActionCode { get; set; }

        public string? CallBackURL { get; set; }

        public string? CallBackFunction { get; set; }

        public string? SuccessCallbackFunction { get; set; }

        public bool IsActive { get; set; }

        public int? BusinessObjectFeatureID { get; set; }

        public override bool IsNew => ApplicationFormActionID == 0;

        public override int GetIdentity()
        {
            return ApplicationFormActionID;
        }
    }
}
