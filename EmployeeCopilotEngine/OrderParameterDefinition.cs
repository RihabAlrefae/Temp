using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class OrderParameterDefinition
    {
        public string Code { get; set; }

        public bool IsRequired { get; set; }

        public string Format { get; set; }

        public OrderParamterType Type { get; set; }

        public string LookupCode { get; set; }

        public OrderParameter GeneratedOrderParameter { get; set; }

        public string DefaultValue { get; set; }
    }

    public enum OrderParamterType
    {
        Normal,
        Lookup
    }

    public enum LookupCode
    {
        AREAS,
        PROCEDURES,
        DURATIONS

    }
}
