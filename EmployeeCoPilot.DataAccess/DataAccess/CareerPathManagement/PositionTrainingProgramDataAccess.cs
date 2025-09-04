using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class PositionTrainingProgramDataAccess : BaseDataAccess
    {
        public PositionTrainingProgramDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.PositionTrainingPrograms.FirstOrDefault(record => record.PositionTrainingProgramID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.PositionTrainingPrograms.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByPositionID(int OrganizationPositionID)
        {
            return Context.PositionTrainingPrograms.Where(x => x.OrganizationPositionID == OrganizationPositionID).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.PositionTrainingPrograms.Add(entity as PositionTrainingProgram);
                Context.SaveChanges();
            }
            else
            {
                PositionTrainingProgram dbEntity = this.Get(((PositionTrainingProgram)entity).PositionTrainingProgramID, operatingUserAccountId) as PositionTrainingProgram;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

