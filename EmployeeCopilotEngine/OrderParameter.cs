using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class OrderParameter
    {
        public string ParameterCode { get; set; }

        public object ParameterValue { get; set; }

        public bool IsReady { get; set; }
    }
}
