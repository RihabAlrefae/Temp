using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    [Serializable]
    public class ExecuteOrderResult
    {
        public bool IsSuccess {  get; set; }

        public List<string> ErrorMessages { get; set; }
        
        public List<OrderDefintion> NextOrder {  get; set; }

        public string NextOrdersHTML { get; set; }

        public string HTML { get; set; }

        
    }
}
