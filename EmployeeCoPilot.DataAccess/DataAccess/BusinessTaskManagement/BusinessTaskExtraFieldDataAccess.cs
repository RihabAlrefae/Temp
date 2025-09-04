using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessTaskExtraFieldDataAccess : BaseDataAccess
    {
        public BusinessTaskExtraFieldDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessTaskExtraFields.FirstOrDefault(record => record.BusinessTaskExtraFieldID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.BusinessTaskExtraFields.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByBusinessTask(int businessTaskId, int operatingUserAccountId)
        {
            return Context.BusinessTaskExtraFields.Where(t => t.BusinessTaskID == businessTaskId).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.BusinessTaskExtraFields.Add(entity as BusinessTaskExtraField);

                Context.SaveChanges();
            }
            else
            {
                //Update Record
                
                BusinessTaskExtraField dbEntity = this.Get(((BusinessTaskExtraField)entity).BusinessTaskExtraFieldID, operatingUserAccountId) as BusinessTaskExtraField;//Get the record from DB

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
            BusinessTaskExtraField dbEntity = this.Get(((BusinessTaskExtraField)entity).BusinessTaskExtraFieldID, operatingUserAccountId) as BusinessTaskExtraField;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.BusinessTaskExtraFields.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }
    }
}
