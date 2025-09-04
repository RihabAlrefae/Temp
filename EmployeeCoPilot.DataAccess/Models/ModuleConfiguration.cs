namespace EmployeeCoPilot.DataAccess.Models;

public class BusinessConfiguration : BaseEntity
{
    public int BusinessConfigurationID { get; set; }
    public string BusinessTypeCode { get; set; }
    public string ConfigurationObject { get; set; }
    public override int GetIdentity()
    {
        return BusinessConfigurationID;
    }
}
