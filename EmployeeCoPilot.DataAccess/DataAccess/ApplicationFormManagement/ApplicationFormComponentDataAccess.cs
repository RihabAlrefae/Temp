using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class ApplicationFormComponentDataAccess : BaseDataAccess
    {
        public ApplicationFormComponentDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ApplicationFormComponents.FirstOrDefault(record => record.ApplicationFormComponentID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.ApplicationFormComponents.ToList<BaseEntity>();
        }

        public ApplicationFormComponent GetByComponentUniqueID(int applicationFormID, string componentUniqueID, int operatingUserAccountId)
        {
            return Context.ApplicationFormComponents.FirstOrDefault(u => u.ApplicationFormID == applicationFormID && u.ComponentUniqueID == componentUniqueID);
        }

        public List<ApplicationFormComponent> GetAllByApplicationFormID(int applicationFormID, int operatingUserAccountId)
        {
            return Context.ApplicationFormComponents.Where(u => u.ApplicationFormID == applicationFormID).ToList();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New
                //

                Context.ApplicationFormComponents.Add(entity as ApplicationFormComponent);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ApplicationFormComponent dbEntity = this.Get(((ApplicationFormComponent)entity).ApplicationFormComponentID, operatingUserAccountId) as ApplicationFormComponent;//Get the record from DB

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
