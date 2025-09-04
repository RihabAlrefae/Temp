namespace EmployeeCoPilot.API.Models;

public class AppSettings
{
    public string QueryDefinitionsPath {  get; set; }

    public string QueryStatementsPath { get; set; }

    public string LookupStatementsPath { get; set; }

    public string HTMLTemplatesPath { get; set; }
    public string PDFTemplatePath { get; set; }

    public string CardsDefinitionPath { get; set; }

    public string HTMLResourcesPath { get; set; }
    public string ConnectionString { get; set; }
    public string Env { get; set; }
    public string WebsiteURL { get; set; }

    public FileConfiguration FileConfiguration { get; set; }

    public string DataPath { get; set; }
    public string LookupsPath { get; set; }
    public string OrdersDefinitionsPath { get; set; }

    public string ReconciliationFolderPath { get; set; }
    public string EngineSettingPath { get; set; }

    public string EncryptionKey { get; set; }

    public string LabelResourcesPath { get; set; }

}

public class FileConfiguration
{
    public string BasePath { get; set; }
    public string InspectionFolderName { get; set; }
    public string ServiceCatalogueItemFolderName { get; set; }
    public string ServiceInstanceStepFolderName { get; set; }
}
