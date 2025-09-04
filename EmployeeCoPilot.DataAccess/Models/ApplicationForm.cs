using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class ApplicationForm : BaseEntity
    {
        public ApplicationForm() : base() { }
        public int ApplicationFormID { get; set; }

        public string InitializationURL { get; set; }

        public string FormCode { get; set; }

        public string? ActionsHTML { get; set; }

        public string? ContentHTMLPath { get; set; }

        public string? SaveSuccessURL { get; set; }

        public string? JavascriptFileName { get; set; }

        public string ApplicationFormTypeCode { get; set; }

        public string? FormTitle { get; set; }
        public string? FormIcon { get; set; }
        public string? ViewURL { get; set; }
        public string? ReturnBackURL { get; set; }

        public string? NewURL { get; set; }

        public override bool IsNew => ApplicationFormID == 0;

        public override int GetIdentity()
        {
            return ApplicationFormID;
        }

        [NotMapped]
        public List<ApplicationFormComponent> ActiveComponents { get; set; }
    }
}
