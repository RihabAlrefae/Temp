using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class ExceptionLog : BaseEntity
    {
        public ExceptionLog() : base() { }

        public int ExceptionLogID { get; set; }

        public int OperatingUserAccountID { get; set; }

        public string ExceptionMessage { get; set; }

        public string StackTrace { get; set; }

        public string? FunctionalityCode { get; set; }
        

        public override bool IsNew => ExceptionLogID == 0;

        public override int GetIdentity()
        {
            return ExceptionLogID;
        }
    }
}
