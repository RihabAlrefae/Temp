using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class ApplicationFormBusinessLogic : BaseBusinessLogic
{
    public ApplicationFormBusinessLogic() : base()
    {

    }

    public ApplicationFormBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        ApplicationFormDataAccess entityDataAccess = new ApplicationFormDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ApplicationForm;

        return createdEntity;
    }

    public ApplicationForm GetByFormCode(string formCode, int operatingUserAccountId)
    {
        ApplicationFormDataAccess entityDataAccess = new ApplicationFormDataAccess(Context);

        ApplicationForm applicationForm = entityDataAccess.GetByFormCode(formCode, operatingUserAccountId) as ApplicationForm;

        ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(Context, this.BusinessValidationResults);

        applicationForm.ActiveComponents = applicationFormComponentBusinessLogic.GetAllByApplicationFormID(applicationForm.ApplicationFormID, operatingUserAccountId);

        return applicationForm;
    }
}
