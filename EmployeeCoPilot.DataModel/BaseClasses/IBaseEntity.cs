using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataModel.BaseClasses
{
    


    [Serializable]
    public class BusinessValidationResult
    {
        public int Id { get; set; }
        public ValidationResultType ValidationType { get; set; }

        public string ValidationText { get; set; }

        public string ValidationCode { get; set; }

        public bool LocalizedNeeded { get; set; }

        public List<string> EnglishDelimetersValues { get; set; }

        public List<string> ArabicDelimetersValues { get; set; }
    }

    public enum ValidationResultType
    {
        Error,
        Warning,
        Success
    }

    public enum TargetAction
    {
        New,
        Save,
        Delete
    }
}
