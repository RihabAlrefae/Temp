using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    [Serializable]
    public class BusinessValidationResult
    {
        public ValidationResultType ValidationType { get; set; }

        public string ValidationText { get; set; }

        public string ValidationCode { get; set; }

        public bool LocalizedNeeded { get; set; }

        public List<string> EnglishDelimetersValues { get; set; }

        public List<string> ArabicDelimetersValues { get; set; }
    }

    [Serializable]
    public class BusinessValidationException : Exception
    {
        private List<BusinessValidationResult> businessValidationResults;

        public BusinessValidationException()
        {
        }

        public BusinessValidationException(List<BusinessValidationResult> businessValidationResults)
        {
            this.businessValidationResults = businessValidationResults;
        }

        public BusinessValidationException(string? message) : base(message)
        {
        }

        public BusinessValidationException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
    public enum ValidationResultType
    {
        Error,
        Warning,
        Success
    }
}
