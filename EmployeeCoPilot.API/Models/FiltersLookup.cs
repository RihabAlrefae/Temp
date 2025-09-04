namespace EmployeeCoPilot.API.Models
{
    public class FiltersLookup
    {
        public string Key { get; set; }

        public FiltersLookupType Type { get; set; }

        public string? SelectDataSource { get; set; }
        public string? CacheKeySource { get; set; }

        public List<FilterLookupStaticValue>? StaticValues { get; set; }
    }

    public class FilterLookupStaticValue
    {
        public string Id { get; set; }

        public string DisplayValue { get; set; }

        public string? DisplaySubValue { get; set; }
    }

    public enum FiltersLookupType
    {
        Static,
        DataSource,
        Cache
    }
}
