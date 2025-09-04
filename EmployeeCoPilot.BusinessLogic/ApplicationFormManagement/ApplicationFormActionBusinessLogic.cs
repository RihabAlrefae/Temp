using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class ApplicationFormActionBusinessLogic : BaseBusinessLogic
{
    public ApplicationFormActionBusinessLogic() : base()
    {

    }

    public ApplicationFormActionBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        ApplicationFormActionDataAccess entityDataAccess = new ApplicationFormActionDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ApplicationFormAction;

        return createdEntity;
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        ApplicationFormActionDataAccess entityDataAccess = new ApplicationFormActionDataAccess(Context);

        return entityDataAccess.GetAll(operatingUserAccountId);
    }

    public ApplicationFormAction GetByFromActionCode(string formActionCode, int applicationFormId, int operatingUserAccountId)
    {
        List<BaseEntity> list = this.GetAll(operatingUserAccountId).ToList();

        foreach (BaseEntity baseEntity in list)
        {
            if (((ApplicationFormAction)baseEntity).ActionCode == formActionCode &&
                ((ApplicationFormAction)baseEntity).ApplicationFormID == applicationFormId)
            {
                return baseEntity as ApplicationFormAction;
            }
        }

        return null;
    }
}
