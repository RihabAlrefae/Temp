using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class FormInitContainer
    {
        public string URL { get; set; }
        public string FormCode { get; set; }

        public string ObjectID { get; set; }

        public string FormEncoder { get; set; }
        public List<FormComponentContainer> FormComponentContainers { get; set; }

        public object ObjectInitializationData { get; set; }
        public string Validations { get; set; }

        public string Actions { get; set; }

        public string FormTitle { get; set; }
        public string FormIcon { get; set; }

        public string ContentHTML { get; set; }

        public string JavascriptFileName { get; set; }

    }

    public class FormComponentContainer
    {
        public string URL { get; set; }
        public string ComponentUniqueID { get; set; }

        public int ApplicationFormComponentId { get; set; }
        public string Validations { get; set; }
    }
}
