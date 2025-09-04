using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class UserAccountBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public UserAccountBusinessLogic() : base()
    {

    }

    public UserAccountBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        UserAccountDataAccess userAccountDataAccess = new UserAccountDataAccess(Context);

        return userAccountDataAccess.Get(id, 1);
    }

    public List<BaseEntity> GetAllByDepartmentId(int departmentId, int operatingUserAccountId)
    {
        UserAccountDataAccess userAccountDataAccess = new UserAccountDataAccess(Context);

        return userAccountDataAccess.GetAllByDepartmentId(departmentId, 1);
    }

    public UserAccount GetByUserName(string userName)
    {
        UserAccountDataAccess userAccountDataAccess = new UserAccountDataAccess(Context);

        return userAccountDataAccess.GetByUserName(userName);
    }


     public List<UserAccount> GetUsersForLookup()
    {
        UserAccountDataAccess userAccountDataAccess = new UserAccountDataAccess(Context);
        return userAccountDataAccess.GetAll(-1).Cast<UserAccount>().ToList();
    }



    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        UserAccountDataAccess userAccountDataAccess = new UserAccountDataAccess(Context);

        var createdUserAccount = userAccountDataAccess.Save(entity, 1) as UserAccount;

        UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new UserInSystemRoleBusinessLogic(Context, this.BusinessValidationResults);

        //UserInSystemRole userInSystemRole = new UserInSystemRole
        //{
        //    SystemRoleID = 1,
        //    CreatedByUserAccountID = 1,
        //    CreationDate = DateTime.Now,
        //    ModifiedByUserAccountID = 1,
        //    ModificationDate = DateTime.Now
        //};

        //List<UserInSystemRole> roles = new List<UserInSystemRole> { userInSystemRole };

        //// Assign roles to the created user account
        //foreach (var role in roles)
        //{
        //    role.UserAccountID = createdUserAccount.UserAccountID;

        //    userInSystemRoleBusinessLogic.ValidateAndPerformSave(role, operatingUserAccountId);
        //}

        return createdUserAccount;
    }

    public UserAccount AuthenticateUser(string userName)
    {
        UserAccountDataAccess userAccountDataAccess = new UserAccountDataAccess(Context);

        var userAccount = userAccountDataAccess.AuthenticateUser(userName);

        if (userAccount == null)
        {
            userAccount = new UserAccount();

            userAccount.BusinessValidationResults = new List<BusinessValidationResult>()
            {
                new BusinessValidationResult { ValidationCode="UNAUTHENTICATED_USER"}
            };
        }

        return userAccount;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new UserAccount();
    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        int.TryParse(formInitContainer.ObjectID, out int parsedId);

        UserAccount dbUserAccount = this.Get(parsedId, operatingUserAccountId) as UserAccount;

        if (dbUserAccount == null)
        {
            return null;
        }
        else
        {
            UserAccount userAccount = new UserAccount();

            userAccount.UserAccountID = dbUserAccount.UserAccountID;

            userAccount.IsActive = dbUserAccount.IsActive;

            return userAccount;
        }
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        UserAccount userAccountEntity = new UserAccount();

        userAccountEntity.IsActive = true;

        return userAccountEntity;
    }

    public override BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {
        //if (baseEntity != null)
        //{
        //    baseEntity.BusinessValidationResults = new List<BusinessValidationResult>
        //    {
        //        new BusinessValidationResult { ValidationText = "Wrong!" }
        //    };
        //}

        return baseEntity;
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        UserAccount userAccount = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            userAccount = this.Get(int.Parse(objectId), operatingUserAccountId) as UserAccount;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            //if (formCode == FormCodes.DeveloperProfile)
            //{
            //    additionalData.Add(RECAPConstants.BusinessEntityConstants.BUSINESS_ENTITY_TYPE_CODE,
            //        RECAPConstants.BusinessEntityConstants.DEVELOPER_BUSINESS_ENTITY_TYPE);
            //}
            //else if (formCode == FormCodes.BankProfile)
            //{
            //    additionalData.Add(RECAPConstants.BusinessEntityConstants.BUSINESS_ENTITY_TYPE_CODE,
            //        RECAPConstants.BusinessEntityConstants.BANK_BUSINESS_ENTITY_TYPE);
            //}
            //else if (formCode == FormCodes.AgencyProfile)
            //{
            //    additionalData.Add(RECAPConstants.BusinessEntityConstants.BUSINESS_ENTITY_TYPE_CODE,
            //        RECAPConstants.BusinessEntityConstants.AGENCY_BUSINESS_ENTITY_TYPE);
            //}

            userAccount = InitializeNewEntity(operatingUserAccountId, additionalData) as UserAccount;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            userAccount.UserAccountID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass businessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        businessLogicBaseClass.ConvertToModel(userAccount, formContent, formCode, objectId, operatingUserAccountId);

        return userAccount;
    }
}
