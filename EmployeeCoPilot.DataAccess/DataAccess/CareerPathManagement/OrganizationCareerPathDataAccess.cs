using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class OrganizationCareerPathDataAccess : BaseDataAccess
    {
        public OrganizationCareerPathDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.OrganizationCareerPaths.FirstOrDefault(record => record.OrganizationCareerPathID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.OrganizationCareerPaths.ToList<BaseEntity>();
        }

        public List<OrganizationCareerPath> GetBySectionID(int OrganizationSectionID)
        {
            return Context.OrganizationCareerPaths.Where(x => x.OrganizationSectionID == OrganizationSectionID).ToList();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.OrganizationCareerPaths.Add(entity as OrganizationCareerPath);
                Context.SaveChanges();
            }
            else
            {
                OrganizationCareerPath dbEntity = this.Get(((OrganizationCareerPath)entity).OrganizationCareerPathID, operatingUserAccountId) as OrganizationCareerPath;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

