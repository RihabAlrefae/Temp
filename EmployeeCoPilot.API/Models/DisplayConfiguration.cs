namespace EmployeeCoPilot.API.Models
{
    public class DisplayConfiguration
    {
        public bool IsDisplayed { get; set; }
        public string DisplayName { get; set; }

        public string DataIgnoreValue { get; set; }

        public FilterFieldType? FilterType { get; set; }

        public string? LookupKey {  get; set; }

    }

    public enum FilterFieldType
    {
        Text,
        Date,
        DropDownList,
        MultiSelectDropDownList
    }
}
