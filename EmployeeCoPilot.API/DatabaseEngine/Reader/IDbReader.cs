using System.Data;

namespace EmployeeCoPilot.API.DatabaseEngine.Reader
{
    public interface IDbReader
    {
        DataTable GetTabularData(string script, int operatingUserAccountId);
    }
}
