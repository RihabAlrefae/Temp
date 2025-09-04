using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class QueryExecutionTrailBusinessLogic : BaseBusinessLogic
{
    public QueryExecutionTrailBusinessLogic() : base()
    {

    }

    public QueryExecutionTrailBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        QueryExecutionTrailDataAccess entitDataAccess = new QueryExecutionTrailDataAccess(Context);

        var createdEntity = entitDataAccess.Save(entity, operatingUserAccountId) as QueryExecutionTrail;

        return createdEntity;
    }
}
