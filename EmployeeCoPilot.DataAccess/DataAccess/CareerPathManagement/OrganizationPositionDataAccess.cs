using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class OrganizationPositionDataAccess : BaseDataAccess
    {
        public OrganizationPositionDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.OrganizationPositions.FirstOrDefault(record => record.OrganizationPositionID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.OrganizationPositions.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByCareerPathID(int OrganizationCareerPathID)
        {
            return Context.OrganizationPositions.Where(x => x.OrganizationCareerPathID == OrganizationCareerPathID).ToList<BaseEntity>();
        }

    }
}

