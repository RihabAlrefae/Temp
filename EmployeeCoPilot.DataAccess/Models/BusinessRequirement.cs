using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class BusinessRequirement : BaseEntity
    {
        public BusinessRequirement() : base() { }
        public int BusinessRequirementID { get; set; }

        public int BusinessRequirementPriorityID { get; set; }

        public int RequestedByUserAccountID { get; set; }

        public int? RequestedFromSectorID { get; set; }
        public int? RequestedFromDepartmentID { get; set; }
        public int? RequestedFromSectionID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string RefrenceNumber { get; set; }

        public override bool IsNew => BusinessRequirementID == 0;

        public override int GetIdentity()
        {
            return this.BusinessRequirementID;
        }
    }

    public partial class VW_BUSINESS_REQUIREMENT_BASIC_DETAILS : BaseEntity
    {
        public VW_BUSINESS_REQUIREMENT_BASIC_DETAILS() : base() { }

        [Key]
        public int BusinessRequirementID { get; set; }
        public string Title { get; set; }

        public string? Description { get; set; }

        public string? RefrenceNumber { get; set; }

        public int BusinessRequirementPriorityID { get; set; }

        public int RequestedByUserAccountID { get; set; }

        public int? RequestedFromSectorID { get; set; }

        public int? RequestedFromDepartmentID { get; set; }

        public int? RequestedFromSectionID { get; set; }

        public string? ArabicSectorName { get; set; }

        public string? EnglishSectorName { get; set; }

        public string? ArabicDepartmentName { get; set; }

        public string? EnglishDepartmentName { get; set; }

        public string? ArabicSectionName { get; set; }

        public string? EnglishSectionName { get; set; }

        public string CreatedByName { get; set; }
        public string UpdateByName { get; set; }


        public override bool IsNew => BusinessRequirementID == 0;

        public override int GetIdentity()
        {
            return this.BusinessRequirementID;
        }
    }

    public struct OrgChartSearchCriterias
    {
        public const string SERACH_TEXT = "SearchText";
        public const string SECTOR_ID = "SectorId";
        public const string DEPARTMENT_ID = "DepartmentId";
    }
}
