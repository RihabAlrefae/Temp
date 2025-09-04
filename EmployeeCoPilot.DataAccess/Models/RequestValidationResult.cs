using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class RequestValidationResult
    {
        public List<string> ErrorCodes { get; set; }

        public UserAccount OperatingUserAccount { get; set; }
    }
}
