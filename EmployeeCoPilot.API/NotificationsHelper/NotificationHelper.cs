using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.DataAccess.DTO;

namespace EmployeeCoPilot.API.NotificationsHelper
{
    public static class NotificationHelper
    {
        public static NotificationContainer CreateNotification(
            NotificationTemplate template,
            NotificationEntity entity,
            string formCode,
            ApplicationUIManager uiManager)
        {
            var emailHTML = uiManager.LoadHTML(template.HTMLTemplate);
            emailHTML = uiManager.PopulateHTMLData(emailHTML, formCode, entity);

            var emails = template.OtherEmailAddress
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            return new NotificationContainer
            {
                Emailto = emails,
                Subject = template.EmailSubject,
                BodyHTML = emailHTML
            };
        }
    }
    public static class NotificationMessages
    {
        private static Dictionary<string, (string ArabicHeader, string EnglishHeader, string ArabicFooter, string EnglishFooter)> Messages; 

        public static void ApplyOperationMessages(NotificationEntity entity, string operationType, Dictionary<string, (string ArabicHeader, string EnglishHeader, string ArabicFooter, string EnglishFooter)> businessTypesMessages)
        {
            Messages = businessTypesMessages;

            if (Messages.TryGetValue(operationType, out var messages))
            {
                entity.RequestArabicHeader = messages.ArabicHeader;
                entity.RequestEnglishHeader = messages.EnglishHeader;
                entity.RequestArabicFooter = messages.ArabicFooter;
                entity.RequestEnglishFooter = messages.EnglishFooter;
            }
            else
            {
                // Default fallback messages for unknown operation types
                entity.RequestArabicHeader = "تم تحديث الطلب الخدمة ";
                entity.RequestEnglishHeader = "The request has been updated";
                entity.RequestArabicFooter = "يمكنك مراجعة الطلب من خلال الرابط التالي";
                entity.RequestEnglishFooter = "You can Review and approve using the link below:";
            }
        }

        // Method to add new operation types dynamically if needed
        public static void AddOperationType(string operationType, string arabicHeader, string englishHeader, string arabicFooter, string englishFooter)
        {
            Messages[operationType] = (arabicHeader, englishHeader, arabicFooter, englishFooter);
        }

        // Method to check if operation type exists
        public static bool HasOperationType(string operationType)
        {
            return Messages.ContainsKey(operationType);
        }
    }
}
