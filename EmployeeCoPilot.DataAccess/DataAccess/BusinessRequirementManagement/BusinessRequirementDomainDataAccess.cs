using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessRequirementDomainDataAccess : BaseDataAccess
    {
        public BusinessRequirementDomainDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessRequirementDomains.FirstOrDefault(record => record.BusinessRequirementDomainID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            throw new NotImplementedException();
        }

        public List<BaseEntity> GetAllByBusinessRequirementID(int businessRequirementId, int operatingUserAccountId)
        {
            return Context.BusinessRequirementDomains.Where(record => record.BusinessRequirementID == businessRequirementId).ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.BusinessRequirementDomains.Add(entity as BusinessRequirementDomain);

                Context.SaveChanges(); 
            }
            else
            {
                //Update Record

                BusinessRequirementDomain dbEntity = this.Get(((BusinessRequirementDomain)entity).BusinessRequirementDomainID, operatingUserAccountId) as BusinessRequirementDomain;//Get the record from DB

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
            BusinessRequirementDomain dbEntity = this.Get(((BusinessRequirementDomain)entity).BusinessRequirementDomainID, operatingUserAccountId) as BusinessRequirementDomain;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.BusinessRequirementDomains.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }
    }
}
