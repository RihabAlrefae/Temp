using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class SystemRoleCardDataAccess : BaseDataAccess
    {
        public SystemRoleCardDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.SystemRoleCards.FirstOrDefault(record => record.SystemRoleCardID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.SystemRoleCards.ToList<BaseEntity>();
        }

        public List<UserSystemRoleCard> GetAllByUserAccountID(int userAccountId, int operatingUserAccountId)
        {
            var result = from sysRoleCard in Context.SystemRoleCards
                         join userInRole in Context.UserInSystemRoles on sysRoleCard.SystemRoleID equals userInRole.SystemRoleID
                         join sysCard in Context.SystemCards on sysRoleCard.SystemCardID equals sysCard.SystemCardID
                         where userInRole.UserAccountID == userAccountId && sysCard.IsActive == true
                         select new UserSystemRoleCard { SystemCardCode = sysCard.Code, SystemCardID = sysCard.SystemCardID };

            return result.ToList();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.SystemRoleCards.Add(entity as SystemRoleCard);

                //await _context.SaveChangesAsync();
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                SystemRoleCard dbEntity = this.Get(((SystemRoleCard)entity).SystemRoleCardID, operatingUserAccountId) as SystemRoleCard;//Get the record from DB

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
