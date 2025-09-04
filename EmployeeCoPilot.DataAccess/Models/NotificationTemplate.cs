using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.API.Models
{
    public class NotificationTemplate : BaseEntity
    {
        public int NotificationTemplateID { get; set; }
        public int WorkflowDefinitionStepID { get; set; }
        public string EmailSubject { get; set; }
        public string HTMLTemplate { get; set; }
        public string? OtherEmailAddress { get; set; }

        public override bool IsNew => NotificationTemplateID == 0;

        public override int GetIdentity()
        {
            return NotificationTemplateID;
        }
    }

    public class NotificationEntity : BaseEntity
    {
        public string StepOwnerName { get; set; }
        public string ServiceArabicName { get; set; }
        public string ServiceEnglishName { get; set; }
        public string ServiceCode { get; set; }
        public string ArabicServiceBusinessOwner { get; set; }
        public string EnglishServiceBusinessOwner { get; set; }
        public string ArabicServiceType { get; set; }
        public string EnglishServiceType { get; set; }
        public string RequestArabicHeader { get; set; }
        public string RequestEnglishHeader { get; set; }
        public string RequestArabicFooter { get; set; }
        public string RequestEnglishFooter { get; set; }
        public DateTime SendDateTime { get; set; }
        public string RequestURL { get; set; }

        public override bool IsNew => false;

        public override int GetIdentity()
        {
            return 0;
        }
    }
}
