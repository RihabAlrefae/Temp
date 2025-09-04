using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessRequirementObjectiveDataAccess : BaseDataAccess
    {
        public BusinessRequirementObjectiveDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessRequirementObjectives.FirstOrDefault(record => record.BusinessRequirementObjectiveID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            throw new NotImplementedException();
        }

        public List<BaseEntity> GetAllByBusinessRequirementID(int businessRequirementId, int operatingUserAccountId)
        {
            return Context.BusinessRequirementObjectives.Where(record => record.BusinessRequirementID == businessRequirementId).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.BusinessRequirementObjectives.Add(entity as BusinessRequirementObjective);

                Context.SaveChanges(); 
            }
            else
            {
                //Update Record

                BusinessRequirementObjective dbEntity = this.Get(((BusinessRequirementObjective)entity).BusinessRequirementObjectiveID, operatingUserAccountId) as BusinessRequirementObjective;//Get the record from DB
                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }

        public override BaseEntity Delete(BaseEntity entity, int operatingUserAccountId)
        {
            BusinessRequirementObjective dbEntity = this.Get(entity.GetIdentity(), operatingUserAccountId) as BusinessRequirementObjective;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.BusinessRequirementObjectives.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }
    }
}
