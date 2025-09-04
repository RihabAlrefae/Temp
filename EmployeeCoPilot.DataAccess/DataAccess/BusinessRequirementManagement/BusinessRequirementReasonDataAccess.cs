using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessRequirementReasonDataAccess : BaseDataAccess
    {
        public BusinessRequirementReasonDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessRequirementReasons.FirstOrDefault(record => record.BusinessRequirementReasonID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            throw new NotImplementedException();
        }

        public List<BaseEntity> GetAllByBusinessRequirementID(int businessRequirementId, int operatingUserAccountId)
        {
            return Context.BusinessRequirementReasons.Where(record => record.BusinessRequirementID == businessRequirementId).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.BusinessRequirementReasons.Add(entity as BusinessRequirementReason);

                Context.SaveChanges(); 
            }
            else
            {
                //Update Record

                BusinessRequirementReason dbEntity = this.Get(((BusinessRequirementReason)entity).BusinessRequirementReasonID, operatingUserAccountId) as BusinessRequirementReason;//Get the record from DB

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
            BusinessRequirementReason dbEntity = this.Get(((BusinessRequirementReason)entity).BusinessRequirementReasonID, operatingUserAccountId) as BusinessRequirementReason;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.BusinessRequirementReasons.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }
    }
}
