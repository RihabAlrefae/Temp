using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class PositionLeadershipCompetencyDataAccess : BaseDataAccess
    {
        public PositionLeadershipCompetencyDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.PositionLeadershipCompetencies.FirstOrDefault(record => record.PositionLeadershipCompetencyID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.PositionLeadershipCompetencies.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByPositionID(int OrganizationPositionID)
        {
            return Context.PositionLeadershipCompetencies.Where(x => x.OrganizationPositionID == OrganizationPositionID).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.PositionLeadershipCompetencies.Add(entity as PositionLeadershipCompetency);
                Context.SaveChanges();
            }
            else
            {
                PositionLeadershipCompetency dbEntity = this.Get(((PositionLeadershipCompetency)entity).PositionLeadershipCompetencyID, operatingUserAccountId) as PositionLeadershipCompetency;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

