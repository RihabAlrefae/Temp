using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public partial class QueryExecutionTrail : BaseEntity
    {
        public QueryExecutionTrail() : base() { }
        public int QueryExecutionTrailID { get; set; }

        public int UserAccountID { get; set; }

        public string UserOrder { get; set; }

        public string GeneratedSQL { get; set; }

        public string QueryExecutionResultCode { get; set; }

        public string GeneratedHTML { get; set; }

        public string SystemCardCode { get; set; }

        public bool IsExecuted { get; set; }

        public override bool IsNew => QueryExecutionTrailID == 0;

        public override int GetIdentity()
        {
            return QueryExecutionTrailID;
        }
    }

    public enum QueryExectionResultCode
    {
        UNAUTHORIZED,
        NOT_FOUND,
        MISSING_DATA,
        UNKNOWN,
        SUCCESS
    }
}
