using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using Microsoft.EntityFrameworkCore.Query.Internal;


namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;

public class UIInspectionVisitCriteriaBusinessLogic : UIBusinessLogicBaseClass
{
    public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        InspectionVisitCriteria inspectionVisitCriteria = baseEntity as InspectionVisitCriteria;


        return inspectionVisitCriteria;
    }

    public List<BaseEntity> ConvertToListModel(List<InspectionVisitCriteria> baseEntities, FormContent formContent, string formCode, int supportingDocumentLookupID)
    {
        List<BaseEntity> models = new List<BaseEntity>();

        foreach (var componentContent in formContent.ComponentContents)
        {
            var componentUniqueId = componentContent.ComponentUnqiueId;

            int inspectionVisitCriteriaId = (GetFieldValue(formContent, componentUniqueId, "", "InspectionVisitCriteriaID", typeof(int?)) as int?).Value;
            InspectionVisitCriteria? inspectionVisitCriteria = baseEntities.FirstOrDefault(c => c.InspectionVisitCriteriaID == inspectionVisitCriteriaId)!;

            var value = (GetFieldValue(formContent, componentUniqueId, "", "CriteriaValue", typeof(int?)) as int?);
            inspectionVisitCriteria.Value = (value.HasValue) ? value.Value : null;
            inspectionVisitCriteria.Notes = GetFieldValue(formContent, componentUniqueId, "", "Note", typeof(string)) as string;
            var attachments = GetFieldValue(formContent, componentUniqueId, "", "AttachmentFileNames", typeof(string)) as string;
            if (!string.IsNullOrEmpty(attachments))
            {
                inspectionVisitCriteria.AttachmentFiles = new List<string>();

                var attachmentArray = attachments.Split(",");
                foreach(var attachment in attachmentArray)
                {
                    var attachmentPath = attachment.Trim();
                    inspectionVisitCriteria.AttachmentFiles.Add(attachmentPath);
                }
            }
            inspectionVisitCriteria.SupportingDocumentLookupId = supportingDocumentLookupID;
            models.Add(inspectionVisitCriteria);
            

        }

        return models;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");

        return formHTML;
    }
}
