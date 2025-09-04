using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class PositionRequiredSkillDataAccess : BaseDataAccess
    {
        public PositionRequiredSkillDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.PositionRequiredSkills.FirstOrDefault(record => record.PositionRequiredSkillID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.PositionRequiredSkills.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByPositionID(int OrganizationPositionID)
        {
            return Context.PositionRequiredSkills.Where(x => x.OrganizationPositionID == OrganizationPositionID).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.PositionRequiredSkills.Add(entity as PositionRequiredSkill);
                Context.SaveChanges();
            }
            else
            {
                PositionRequiredSkill dbEntity = this.Get(((PositionRequiredSkill)entity).PositionRequiredSkillID, operatingUserAccountId) as PositionRequiredSkill;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

