namespace EmployeeCoPilot.API.Models
{
    public class DecisionDefinition
    {
        public string DecisionCode {  get; set; }

        public string DecisionName { get; set; }

        public string DecisionHTMLTemplatePath {  get; set; }

        public string DecisionAssembly { get; set; }

        public string DecisionMethod{ get; set; }
    }
}
