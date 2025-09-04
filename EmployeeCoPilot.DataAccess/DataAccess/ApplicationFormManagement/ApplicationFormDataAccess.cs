using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class ApplicationFormDataAccess : BaseDataAccess
    {
        public ApplicationFormDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ApplicationForms.FirstOrDefault(record => record.ApplicationFormID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.ApplicationForms.ToList<BaseEntity>();
        }

        public BaseEntity GetByFormCode(string formCode, int operatingUserAccountId)
        {
            return Context.ApplicationForms.FirstOrDefault(u => u.FormCode == formCode);
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New
                //

                Context.ApplicationForms.Add(entity as ApplicationForm);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ApplicationForm dbEntity = this.Get(((ApplicationForm)entity).ApplicationFormID, operatingUserAccountId) as ApplicationForm;//Get the record from DB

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
