using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.ServiceCatalogue
{
    public class ServiceCatalogueItem : BaseEntity
    {
        public int ServiceCatalogueItemID { get; set; }
        public int BaseServiceID { get; set; }
        public string ServiceCode { get; set; }
        public int BusinessOwnerID { get; set; }
        public string ServiceNameArabic { get; set; }
        public string? ServiceNameEnglish { get; set; }
        public string DescriptionArabic { get; set; }
        public string? DescriptionEnglish { get; set; }
        public int ClassificationID { get; set; }
        public int TypeID { get; set; }
        public int? PackegeID { get; set; }
        public int? ModeID { get; set; }
        public int? AvgProcessingTimeID { get; set; }
        public int? ServingTimeID { get; set; }
        public int Version { get; set; }
        public bool IsActive { get; set; }
        public bool IsCritical { get; set; }
        public bool ExcludeRelations { get; set; } = false;
        public bool ExcludeInternalRelations { get; set; } = false;
        public bool ExcludePartners { get; set; } = false;
        public bool ExcludeBeneficiaries { get; set; } = false;
        public bool ExcludeProcedures { get; set; } = false;
        public bool ExcludeFees { get; set; } = false;
        public bool ExcludePaymentMethods { get; set; } = false;
        public bool ExcludeDeliveryChannels { get; set; } = false;
        public bool ExcludeOutputs { get; set; } = false;
        public bool ExcludeIndividualRequirments { get; set; } = false;
        public bool ExcludeCompanyRequirments { get; set; } = false;
        public bool ExcludeTermsAndConditions { get; set; } = false;
        public bool ExcludeSupportedDocuments { get; set; } = false;
        public DateTime? ActivationDate { get; set; }
        public override bool IsNew => ServiceCatalogueItemID == 0;
        public override int GetIdentity()
        {
            return this.ServiceCatalogueItemID;
        }

        [NotMapped]
        public int WorkflowInstanceID { get; set; }
        public virtual ICollection<ServiceDetail> ServiceDetails { get; set; } = new List<ServiceDetail>();
        public virtual ICollection<ServiceRelation> ServiceRelations { get; set; } = new List<ServiceRelation>();

    }

    public class VW_SERVICE_CATALOGUE_ITEM : BaseEntity
    {
        public VW_SERVICE_CATALOGUE_ITEM() : base() { }

        [Key]
        public int ServiceCatalogueItemID { get; set; }
        public int BaseServiceID { get; set; }
        public string ServiceCode { get; set; }
        public int? BusinessOwnerID { get; set; }
        public string? EnglishBusinessOwnerName { get; set; }
        public string? ArabicBusinessOwnerName { get; set; }
        public string ServiceNameArabic { get; set; }
        public string? ServiceNameEnglish { get; set; }
        public string DescriptionArabic { get; set; }
        public string? DescriptionEnglish { get; set; }
        public int ClassificationID { get; set; }
        public int TypeID { get; set; }
        public int? PackegeID { get; set; }
        public int? ModeID { get; set; }
        public int? AvgProcessingTimeID { get; set; }
        public int? ServingTimeID { get; set; }
        public int Version { get; set; }
        public bool IsActive { get; set; }
        public bool IsCritical { get; set; }
        public bool ExcludeRelations { get; set; } = false;
        public bool ExcludeInternalRelations { get; set; } = false;
        public bool ExcludePartners { get; set; } = false;
        public bool ExcludeBeneficiaries { get; set; } = false;
        public bool ExcludeProcedures { get; set; } = false;
        public bool ExcludeFees { get; set; } = false;
        public bool ExcludePaymentMethods { get; set; } = false;
        public bool ExcludeDeliveryChannels { get; set; } = false;
        public bool ExcludeOutputs { get; set; } = false;
        public bool ExcludeIndividualRequirments { get; set; } = false;
        public bool ExcludeCompanyRequirments { get; set; } = false;
        public bool ExcludeTermsAndConditions { get; set; } = false;
        public bool ExcludeSupportedDocuments { get; set; } = false;
        public DateTime? ActivationDate { get; set; }
        public override bool IsNew => ServiceCatalogueItemID == 0;
        public override int GetIdentity()
        {
            return this.ServiceCatalogueItemID;
        }

        [NotMapped]
        public int WorkflowInstanceID { get; set; }
    }
    public partial class VW_SERVICE_CATALOGUE_ITEMS_LIST : BaseEntity
    {
        public VW_SERVICE_CATALOGUE_ITEMS_LIST() : base() { }

        [Key]
        public int ServiceCatalogueItemID { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceNameArabic { get; set; }
        public string? ServiceNameEnglish { get; set; }
        public int? BaseServiceID { get; set; }
        public string? EnglishBaseServiceName { get; set; }
        public string? ArabicBaseServiceName { get; set; }
        public int? PackegeID { get; set; }
        public string? ArabicPackageName { get; set; }
        public string? EnglishPackageName { get; set; }
        public int Version { get; set; }
        public bool IsActive { get; set; }
        public int? BusinessOwnerID { get; set; }
        public string? EnglishBusinessOwnerName { get; set; }
        public string? ArabicBusinessOwnerName { get; set; }
        public int? ClassificationID { get; set; }
        public DateTime? ActivationDate { get; set; }
        public override int GetIdentity()
        {
            return this.ServiceCatalogueItemID;
        }
    }

    //public class ServiceCatalogueItemsListSearchCriteria
    //{
    //    public int OwnerUserAccountID { get; set; }

    //    public string SearchText { get; set; }

    //    public bool ShowActiveServices { get; set; }

    //}
    public class ServiceCatalogueItemsListAdvanceSearchCriteria
    {
        public int? OwnerUserAccountID { get; set; }

        public string? SearchText { get; set; }

        public bool? ShowActiveServices { get; set; }
        public int? BaseServiceId { get; set; }
        public int? BusinessOwnerId { get; set; }
        public int? PackageId { get; set; }
        public int? ServiceTypeId { get; set; }
        public int? ServiceClassificationId { get; set; }
        public bool OnlyLastVersion { get; set; } = false;
        public string? ServiceName { get; set; }
        public string? ServiceCode { get; set; }
        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }

    }

    public struct ServiceCatalogueSearchCriterias
    {
        public const string SERACH_TEXT = "SearchText";
        public const string SHOW_ACTIVE = "ShowActive";

        public const string BASE_SERVICE= "BaseServiceId";
        public const string BUSINESS_OWNER = "BusinessOwnerId";
        public const string PACKAGE = "PackageId";
        public const string SERVICE_TYPE = "ServiceTypeId";
        public const string SERVICE_CLASSIFICATION = "ServiceClassificationId";
        public const string ONLY_LASTVERSION = "OnlyLastVersion";
        public const string SERVICE_NAME = "ServiceName";
        public const string SERVICE_CODE = "ServiceCode";
    }


}
