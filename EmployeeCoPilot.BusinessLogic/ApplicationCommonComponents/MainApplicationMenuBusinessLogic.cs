using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class MainApplicationMenuBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public MainApplicationMenuBusinessLogic() : base()
    {

    }

    public MainApplicationMenuBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        return null;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }
}
