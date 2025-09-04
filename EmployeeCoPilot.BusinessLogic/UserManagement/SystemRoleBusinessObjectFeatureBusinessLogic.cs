using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class SystemRoleBusinessObjectFeatureBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public SystemRoleBusinessObjectFeatureBusinessLogic() : base()
    {

    }

    public SystemRoleBusinessObjectFeatureBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        SystemRoleBusinessObjectFeatureDataAccess entityDataAccess = new SystemRoleBusinessObjectFeatureDataAccess(this.Context);

        return entityDataAccess.Get(id, 1);
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        SystemRoleBusinessObjectFeatureDataAccess entityDataAccess = new SystemRoleBusinessObjectFeatureDataAccess(this.Context);

        return entityDataAccess.GetAll(operatingUserAccountId);
    }


    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        SystemRoleBusinessObjectFeatureDataAccess entityDataAccess = new SystemRoleBusinessObjectFeatureDataAccess(this.Context);

        return entityDataAccess.Save(entity, operatingUserAccountId);
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new SystemRoleBusinessObjectFeature();
    }

}
