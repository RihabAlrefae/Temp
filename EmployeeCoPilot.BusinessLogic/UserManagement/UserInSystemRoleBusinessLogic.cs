using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class UserInSystemRoleBusinessLogic : BaseBusinessLogic
{
    public UserInSystemRoleBusinessLogic() : base()
    {

    }

    public UserInSystemRoleBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public List<BaseEntity> GetByUserAccountId(int userAccountId, int operatingUserAccountId)
    {
        UserInSystemRoleDataAccess userInSystemRoleDataAccess = new UserInSystemRoleDataAccess(Context);

        return userInSystemRoleDataAccess.GetByUserAccountId(userAccountId, operatingUserAccountId);
    }

    public List<BaseEntity> GetRolesByUserAccountId(int userAccountId, int operatingUserAccountId)
    {
        UserInSystemRoleDataAccess userInSystemRoleDataAccess = new UserInSystemRoleDataAccess(Context);

        return userInSystemRoleDataAccess.GetUserRoles(userAccountId, operatingUserAccountId);
    }

    public List<BaseEntity> GetAllUsersByRole (string role, int operatingUserAccountId)
    {
        UserInSystemRoleDataAccess userInSystemRoleDataAccess = new UserInSystemRoleDataAccess(Context);
        return userInSystemRoleDataAccess.GetAllUsersByRole(role, operatingUserAccountId);
    }

    public bool UserHasRole(List<BaseEntity> userRoles, string roleNameToCheck, int operatingUserAccountId)

    {
        UserInSystemRoleDataAccess userInSystemRoleDataAccess = new UserInSystemRoleDataAccess(Context);

        return userInSystemRoleDataAccess.UserHasRole(userRoles, roleNameToCheck, operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        UserInSystemRoleDataAccess userInSystemRoleDataAccess = new UserInSystemRoleDataAccess(Context);

        var createdRole = userInSystemRoleDataAccess.Save(entity, 1) as UserAccount;

        return createdRole;
    }
}
