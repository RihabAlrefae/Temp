using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class OrderDefintion
    {
        public string OrderCode {  get; set; }

        public string OrderExpression { get; set; }

        public List<string> HelpingExpression { get; set; }

        public List<string> NextOrderHelpingExpression { get; set; }

        public List<OrderParameterDefinition> OrderParameters { get; set; }

        public List<string> NextOrdersCodes { get; set; }

        public override string ToString()
        {
            string jsonValue = JsonConvert.SerializeObject(this, Formatting.Indented);

            return jsonValue;
        }
    }
}
