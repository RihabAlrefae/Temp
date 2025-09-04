using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class MatchingResult
    {
        public OrderDefintion OrderDefinition { get; set; }

        public double QueryWordMatchingCount {  get; set; }

        public double QueryWordMatchingPerc {  get; set; }

        public double QueryKeyWordMatchingCount { get; set; }
    }

    
}
