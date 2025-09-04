using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class QueryExecutionTrailDataAccess : BaseDataAccess
    {
        public QueryExecutionTrailDataAccess(AppDbContext context) : base(context)
        {

        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.QueryExecutionTrails.Add(entity as QueryExecutionTrail);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                QueryExecutionTrail dbEntity = this.Get(((QueryExecutionTrail)entity).UserAccountID, operatingUserAccountId) as QueryExecutionTrail;//Get the record from DB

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
