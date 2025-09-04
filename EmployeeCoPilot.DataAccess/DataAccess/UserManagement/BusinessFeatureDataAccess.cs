using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessFeatureDataAccess : BaseDataAccess
    {
        public BusinessFeatureDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessFeatures.FirstOrDefault(record => record.BusinessFeatureID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.BusinessFeatures.ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.BusinessFeatures.Add(entity as BusinessFeature);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                BusinessFeature dbEntity = this.Get(((BusinessFeature)entity).BusinessFeatureID, operatingUserAccountId) as BusinessFeature;//Get the record from DB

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
