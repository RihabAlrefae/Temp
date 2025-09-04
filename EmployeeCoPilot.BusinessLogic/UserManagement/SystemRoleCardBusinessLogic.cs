using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class SystemRoleCardBusinessLogic : BaseBusinessLogic
{
    public SystemRoleCardBusinessLogic() : base()
    {

    }

    public SystemRoleCardBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public List<UserSystemRoleCard> GetAllByUserAccountID(int userAccountId, int operatingUserAccountId)
    {
        SystemRoleCardDataAccess entityDataAccess = new SystemRoleCardDataAccess(Context);

        var systemCards = entityDataAccess.GetAllByUserAccountID(userAccountId, operatingUserAccountId);

        return systemCards;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        UserInSystemRoleDataAccess userInSystemRoleDataAccess = new UserInSystemRoleDataAccess(Context);

        var createdRole = userInSystemRoleDataAccess.Save(entity, 1) as UserAccount;

        return createdRole;
    }

}
