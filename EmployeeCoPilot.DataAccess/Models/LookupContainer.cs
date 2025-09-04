using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    [Serializable]
    public class LookupContainer : BaseEntity
    {
        public string Value { get; set; }

        public string ParentValue { get; set; }

        public string Text { get; set; }
        public string TextEnglish { get; set; } = string.Empty;

        public string? Code { get; set; }

        public bool Selected { get; set; }

        public int LookupOrder { get; set; }

        public override int GetIdentity()
        {
            return int.Parse(Value);
        }
    }

    public partial class GeneralLookup : BaseEntity
    {
        public GeneralLookup() : base() { }
        public int GeneralLookupID { get; set; }

        public int? ParentGeneralLookupID { get; set; }
        public string Code { get; set; }

        public string LookupCode { get; set; }
        public int LookupOrder { get; set; }

        public string NameAr { get; set; }

        public string NameEn { get; set; }

        
        public override bool IsNew => GeneralLookupID == 0;

        public override int GetIdentity()
        {
            return GeneralLookupID;
        }
    }
}
