using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.Helpers
{
    public static class LocalizedComponentNameHelper
    {
        private static Dictionary<string, ComponentNameItem>? _componentNames;

        public static string Get(string key, string language)
        {
            EnsureLoaded();

            if (_componentNames!.TryGetValue(key, out var item))
            {
                return language.ToLower() == "ar"
                    ? item.ValueAr ?? key
                    : item.ValueEn ?? key;
            }

            return key;
        }

        private static void EnsureLoaded()
        {
            if (_componentNames != null)
                return;

            string path = Path.Combine(AppContext.BaseDirectory, "Resources", "ServiceCatalogueResources.json");

            if (!File.Exists(path))
            {
                _componentNames = new Dictionary<string, ComponentNameItem>();
                return;
            }

            var json = File.ReadAllText(path);
            var list = JsonSerializer.Deserialize<List<ComponentNameItem>>(json);

            _componentNames = list?
                .Where(x => !string.IsNullOrWhiteSpace(x.Key))
                .ToDictionary(x => x.Key, x => x) ?? new();
        }

        private class ComponentNameItem
        {
            public string Key { get; set; }
            public string ValueAr { get; set; }
            public string ValueEn { get; set; }
        }
    }

}
