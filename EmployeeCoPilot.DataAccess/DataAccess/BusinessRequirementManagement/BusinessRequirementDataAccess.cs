using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessRequirementDataAccess : BaseDataAccess
    {
        public BusinessRequirementDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessRequirements.FirstOrDefault(record => record.BusinessRequirementID == id);
        }

        public BaseEntity GetFullBasicDetails(int id, int operatingUserAccountId)
        {
            return Context.VW_BUSINESS_REQUIREMENT_BASIC_DETAILS.FirstOrDefault(record => record.BusinessRequirementID == id);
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

                Context.BusinessRequirements.Add(entity as BusinessRequirement);

                Context.SaveChanges();
            }
            else
            {
                //Update Record

                BusinessRequirement dbEntity = this.Get(((BusinessRequirement)entity).BusinessRequirementID, operatingUserAccountId) as BusinessRequirement;//Get the record from DB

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
