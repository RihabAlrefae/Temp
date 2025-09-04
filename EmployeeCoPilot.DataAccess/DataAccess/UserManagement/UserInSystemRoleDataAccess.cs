using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class UserInSystemRoleDataAccess : BaseDataAccess
    {
        public UserInSystemRoleDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.UserInSystemRoles.FirstOrDefault(record => record.UserAccountID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.UserInSystemRoles.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetByUserAccountId(int userAccountId, int operatingUserAccountId)
        {
            return this.Context.UserInSystemRoles.Where(o => o.UserAccountID == userAccountId).ToList<BaseEntity>();
        }

        public List<BaseEntity> GetUserRoles(int userAccountId, int operatingUserAccountId)
        {
            return this.Context.VW_USER_PROFILE_ROLES.Where(o => o.UserAccountID == userAccountId)
                .ToList<BaseEntity>();
                                                     
        }
        public List<BaseEntity> GetAllUsersByRole(string roleName, int operatingUserAccountId)
        {
            var result = (from user in Context.UserAccounts
                          join userRole in Context.UserInSystemRoles on user.UserAccountID equals userRole.UserAccountID
                          join role in Context.SystemRoles on userRole.SystemRoleID equals role.SystemRoleID
                          where role.Name == roleName && user.IsActive
                          select user)
                          .Distinct()
                          .ToList<BaseEntity>();

            return result;
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.UserInSystemRoles.Add(entity as UserInSystemRole);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                UserInSystemRole dbEntity = this.Get(((UserInSystemRole)entity).UserAccountID, operatingUserAccountId) as UserInSystemRole;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found

                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }
        public bool UserHasRole(List<BaseEntity> userRoles, string roleNameToCheck, int operatingUserAccountId)
        {
            return userRoles
         .Cast<VW_USER_PROFILE_ROLES>() // because your list comes from this view
         .Any(r => r.RoleName.Equals(roleNameToCheck, StringComparison.OrdinalIgnoreCase));
        }
    }
}
