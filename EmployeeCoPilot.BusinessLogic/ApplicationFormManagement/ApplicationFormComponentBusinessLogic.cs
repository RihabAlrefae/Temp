using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class ApplicationFormComponentBusinessLogic : BaseBusinessLogic
{
    public ApplicationFormComponentBusinessLogic() : base()
    {

    }

    public ApplicationFormComponentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        return this.Context.ApplicationFormComponents.FirstOrDefault(f => f.ApplicationFormComponentID == id);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        ApplicationFormComponentDataAccess entityDataAccess = new ApplicationFormComponentDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ApplicationFormComponent;

        return createdEntity;
    }

    public List<ApplicationFormComponent> GetAllByApplicationFormID(int applicationFormID, int operatingUserAccountId)
    {
        ApplicationFormComponentDataAccess entityDataAccess = new ApplicationFormComponentDataAccess(Context);

        var activeComponents = entityDataAccess.GetAllByApplicationFormID(applicationFormID, operatingUserAccountId);

        return activeComponents;
    }

    public ApplicationFormComponent GetByComponentUniqueID(int applicationFormID, string componentUniqueID, int operatingUserAccountId)
    {
        ApplicationFormComponentDataAccess entityDataAccess = new ApplicationFormComponentDataAccess(Context);

        return entityDataAccess.GetByComponentUniqueID(applicationFormID, componentUniqueID, operatingUserAccountId);
    }
}
