using EmployeeCoPilot.DataAccess.Models;
using System.ComponentModel;

namespace EmployeeCoPilot.API.Models
{
    public class QueryFilterConfiguration
    {
        public FilterType Type { get; set; }

        public string LookupCode { get; set; }

        public string DefaultValue { get; set; }

        public string IgnoreValue { get; set; }

        public bool IsRequired { get; set; }
        public List<LookupContainer> LookupValues { get; set; }

    }

    public enum FilterType
    {
        Date,
        Lookup,
        ConstantValue,
        PlaceHolder
    }
}
