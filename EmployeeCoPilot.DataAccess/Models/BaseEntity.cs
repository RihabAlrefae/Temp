using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models
{
    public abstract class BaseEntity
    {
        public BaseEntity()
        {
            this.BusinessValidationResults = new List<BusinessValidationResult>();
        }
        public int CreatedByUserAccountID { get; set; }

        public int ModifiedByUserAccountID { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime ModificationDate { get; set; }

        public virtual bool IsNew { get; }

        public abstract int GetIdentity();

        [NotMapped]
        public virtual List<BusinessValidationResult> BusinessValidationResults { get; set; }

        [NotMapped]
        public Dictionary<string, List<LookupContainer>> BusinessLookups { get; set; }

    }
}
