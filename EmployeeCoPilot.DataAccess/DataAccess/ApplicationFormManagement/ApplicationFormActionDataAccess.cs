using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class ApplicationFormActionDataAccess : BaseDataAccess
    {
        public ApplicationFormActionDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ApplicationFormActions.FirstOrDefault(record => record.ApplicationFormActionID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.ApplicationFormActions.ToList<BaseEntity>();
        }

        public BaseEntity GetByFromActionCode(string formActionCode, int applicationFormId, int operatingUserAccountId)
        {
            return Context.ApplicationFormActions.FirstOrDefault(u => u.ActionCode == formActionCode && u.ApplicationFormID == applicationFormId);
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.ApplicationFormActions.Add(entity as ApplicationFormAction);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ApplicationFormAction dbEntity = this.Get(((ApplicationFormAction)entity).ApplicationFormActionID, operatingUserAccountId) as ApplicationFormAction;//Get the record from DB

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
