using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class FinanceReconChequeDetail
    {
        public string DraweeBank { get; set; }
        public DateTime DueDate { get; set; }
        public string ChequeNumber { get; set; }
        public decimal Amount { get; set; }
    }

   
}
