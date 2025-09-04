using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using HtmlAgilityPack;

namespace EmployeeCoPilot.BusinessLogic.BaseClasses
{
    public class UIBusinessLogicBaseClass
    {
        public AppDbContext Context { get; set; }

        public List<BusinessValidationResult> BusinessValidationResult { get; set; }

        public UIBusinessLogicBaseClass()
        {

        }

        public UIBusinessLogicBaseClass(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
        {
            Context = context;
            BusinessValidationResult = businessValidationResults;
        }

        public virtual BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            return null;
        }

        public virtual string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {

                return formHTML;
        }

        public virtual string AdjustFormMainActionsToEntityStatus(string actionsHTML, string formCode, BaseEntity baseEntity , int operatingUserAccountId)
        {
            if (baseEntity == null || baseEntity.GetIdentity() == 0)//New Entity
            {
                //remove the delete button
                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(actionsHTML);

                string attributeName = "data-action";
                string attributeValue = "DELETE";
                HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");

                if (elements != null && elements.Count > 0)
                {
                    elements[0].ParentNode.RemoveChild(elements[0]);
                }

                return doc.DocumentNode.InnerHtml;
            }
            else
            {
                return actionsHTML;
            }
        }

        public static HtmlNodeCollection GetControlsByAttributeValue(string html, string attributeName, string attributeValue)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
            return elements;
        }

        public static string RemoveControlByAttributeValue(string html, string attributeName, string attributeValue)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
            if (elements != null && elements.Count > 0)
            {
                foreach (HtmlNode element in elements)
                {
                    element.ParentNode.RemoveChild(element);
                }
            }
            return doc.DocumentNode.InnerHtml;
        }

        public static string DisableControlByAttributeValue(string html, string attributeName, string attributeValue)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
            if (elements != null && elements.Count > 0)
            {
                foreach (HtmlNode element in elements)
                {
                    element.Attributes.Add("disabled", "true");
                }
            }
            return doc.DocumentNode.InnerHtml;
        }

        public static string HideControlByAttributeValue(string html, string attributeName, string attributeValue)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
            if (elements != null && elements.Count > 0)
            {
                foreach (HtmlNode element in elements)
                {
                    element.AddClass("d-none");
                }
            }
            return doc.DocumentNode.InnerHtml;
        }





        public static string EnableControlByAttributeValue(string html, string attributeName, string attributeValue)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}='{attributeValue}']");
            if (elements != null && elements.Count > 0)
            {
                foreach (HtmlNode element in elements)
                {
                    if (element.Attributes["disabled"] != null)
                        element.Attributes.Remove("disabled");
                }
            }
            return doc.DocumentNode.InnerHtml;
        }

        public static string DisableControlByAttributeName(string html, string attributeName)
        {
            HtmlDocument doc = new HtmlDocument();

            doc.LoadHtml(html);

            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}]");

            if (elements != null && elements.Count > 0)
            {
                foreach (HtmlNode element in elements)
                {
                    element.Attributes.Add("disabled", "true");
                }
            }

            return doc.DocumentNode.InnerHtml;
        }

        public static HtmlNodeCollection GetControlsByAttributeName(string html, string attributeName)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);
            HtmlNodeCollection elements = doc.DocumentNode.SelectNodes($"//*[@{attributeName}]");
            return elements;
        }


        public object GetFieldValue(FormContent formContent, string componentUnqiueId, string controlId, string propertyName, Type type)
        {
            object fieldValue = null;

            if (formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId) != null &&
                formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId).ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName) != null)
            {
                if (type == typeof(string))
                {
                    fieldValue = formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content;
                }
                else if (type == typeof(int))
                {
                    int parsedValue = 0;

                    if (int.TryParse(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, out parsedValue))
                    {
                        fieldValue = parsedValue;
                    }
                    else
                    {
                        return null;
                    }
                }
                else if (type == typeof(int?))
                {
                    if (!string.IsNullOrWhiteSpace(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content))
                    {
                        int parsedValue = 0;

                        if (int.TryParse(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                    .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, out parsedValue))
                        {
                            fieldValue = parsedValue;
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
                else if (type == typeof(decimal))
                {
                    fieldValue = decimal.Parse(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content);
                }
                else if (type == typeof(decimal?))
                {
                    if (!string.IsNullOrWhiteSpace(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content))
                    {
                        fieldValue = decimal.Parse(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                    .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content);
                    }
                }
                else if (type == typeof(bool))
                {
                    fieldValue = bool.Parse(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content);
                }
                else if (type == typeof(DateTime))
                {
                    fieldValue = DateTime.ParseExact(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, "yyyy-MM-dd", null);
                }
                else if (type == typeof(DateTime?))
                {
                    if (!string.IsNullOrWhiteSpace(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content))
                    {
                        fieldValue = DateTime.ParseExact(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                    .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, "yyyy-MM-dd", null);
                    }
                }
                else if (type == typeof(DateOnly))
                {
                    fieldValue = DateOnly.ParseExact(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, "yyyy-MM-dd", null);
                }
                else if (type == typeof(DateOnly?))
                {
                    if (!string.IsNullOrWhiteSpace(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content))
                    {
                        fieldValue = DateOnly.ParseExact(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                    .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, "yyyy-MM-dd", null);
                    }
                }
                else if(type == typeof(TimeOnly))
                {
                    fieldValue = TimeOnly.ParseExact(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, "HH-mm", null);
                }
                else if (type == typeof(TimeOnly?))
                {
                    if (!string.IsNullOrWhiteSpace(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content))
                    {
                        fieldValue = TimeOnly.ParseExact(formContent.ComponentContents.FirstOrDefault(d => d.ComponentUnqiueId == componentUnqiueId)
                    .ControlContents.FirstOrDefault(c => c.ControlId == controlId || c.PropertyName == propertyName).Content, "HH:mm", null);
                    }
                }

            }

            return fieldValue;
        }
    }
}
