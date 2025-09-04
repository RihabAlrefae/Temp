using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class ExceptionLogDataAccess : BaseDataAccess
    {
        public ExceptionLogDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ExceptionLogs.FirstOrDefault(record => record.ExceptionLogID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            throw new NotImplementedException();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record
                Context.ExceptionLogs.Add(entity as ExceptionLog);

                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ExceptionLog dbEntity = this.Get(((ExceptionLog)entity).ExceptionLogID, operatingUserAccountId) as ExceptionLog;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }
    }
}
