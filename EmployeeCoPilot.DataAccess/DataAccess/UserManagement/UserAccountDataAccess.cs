using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class UserAccountDataAccess : BaseDataAccess
    {
        public UserAccountDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.UserAccounts.FirstOrDefault(record => record.UserAccountID == id);
        }

        public UserAccount GetByUserName(string userName)
        {
            userName = userName.ToLower();
            
            return Context.UserAccounts.FirstOrDefault(record => record.Username.ToLower() == userName);
        }
        public List<BaseEntity> GetAllByDepartmentId(int departmentId, int operatingUserAccountId)
        {
            return Context.UserAccounts.Where(record => record.DepartmentID == departmentId).ToList<BaseEntity>();

        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.UserAccounts.ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.UserAccounts.Add(entity as UserAccount);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                UserAccount dbEntity = this.Get(((UserAccount)entity).UserAccountID, operatingUserAccountId) as UserAccount;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found

                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }

        public UserAccount AuthenticateUser(string userName)
        {
            userName = userName.TrimStart().TrimEnd().ToLower();

            var userAccount = Context.UserAccounts.FirstOrDefault(u => u.Username.ToLower() == userName);

            return userAccount;
        }

        //public async Task<UserAccount> CreateUserAccountAsync(UserAccount userAccount)
        //{
        //    _context.UserAccounts.Add(userAccount);
        //    await _context.SaveChangesAsync();
        //    return userAccount;
        //}
    }
}
