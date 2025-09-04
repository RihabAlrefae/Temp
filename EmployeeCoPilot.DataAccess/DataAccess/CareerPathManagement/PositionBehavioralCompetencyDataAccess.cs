using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class PositionBehavioralCompetencyDataAccess : BaseDataAccess
    {
        public PositionBehavioralCompetencyDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.PositionBehavioralCompetencies.FirstOrDefault(record => record.PositionBehavioralCompetencyID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.PositionBehavioralCompetencies.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByPositionID(int OrganizationPositionID)
        {
            return Context.PositionBehavioralCompetencies.Where(x => x.OrganizationPositionID == OrganizationPositionID).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.PositionBehavioralCompetencies.Add(entity as PositionBehavioralCompetency);
                Context.SaveChanges();
            }
            else
            {
                PositionBehavioralCompetency dbEntity = this.Get(((PositionBehavioralCompetency)entity).PositionBehavioralCompetencyID, operatingUserAccountId) as PositionBehavioralCompetency;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

