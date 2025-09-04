using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class SystemRoleBusinessObjectFeatureDataAccess : BaseDataAccess
    {
        public SystemRoleBusinessObjectFeatureDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.SystemRoleBusinessObjectFeatures.FirstOrDefault(record => record.SystemRoleBusinessObjectFeatureID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.SystemRoleBusinessObjectFeatures.ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.SystemRoleBusinessObjectFeatures.Add(entity as SystemRoleBusinessObjectFeature);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                SystemRoleBusinessObjectFeature dbEntity = this.Get(((SystemRoleBusinessObjectFeature)entity).SystemRoleBusinessObjectFeatureID, operatingUserAccountId) as SystemRoleBusinessObjectFeature;//Get the record from DB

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
