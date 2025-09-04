using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Net.Http.Headers;

public class ExceptionLogBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public ExceptionLogBusinessLogic() : base()
    {

    }

    public ExceptionLogBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public BaseEntity CreateBusinessEntity()
    {
        return new ExceptionLog();
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        ExceptionLogDataAccess entityDataAccess = new ExceptionLogDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ApplicationForm;

        return createdEntity;
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        ExceptionLogDataAccess entityDataAccess = new ExceptionLogDataAccess(Context);
        return entityDataAccess.Get(id, operatingUserAccountId);
    }
    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        int.TryParse(formInitContainer.ObjectID, out int parsedId);

        ExceptionLog dbEntity = this.Get(parsedId, operatingUserAccountId) as ExceptionLog;

        if (dbEntity == null)
        {
            return null;
        }
        else
        {
            return dbEntity;
        }
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        ExceptionLog newEntity = new ExceptionLog();

        return newEntity;
    }
}
