using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessFeatureBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessFeatureBusinessLogic() : base()
    {

    }

    public BusinessFeatureBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessFeatureDataAccess entityDataAccess = new BusinessFeatureDataAccess(this.Context);

        return entityDataAccess.Get(id, 1);
    }

    public BaseEntity GetByBusinessFeatureCode(string code, int operatingUserAccountId)
    {
        List<BaseEntity> list = this.GetAll(operatingUserAccountId).ToList();

        foreach (BaseEntity baseEntity in list)
        {
            if (((BusinessFeature)baseEntity).BusinessFeatureCode == code)
            {
                return baseEntity;
            }
        }

        return null;
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        BusinessFeatureDataAccess entityDataAccess = new BusinessFeatureDataAccess(this.Context);

        return entityDataAccess.GetAll(operatingUserAccountId);
    }
    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessFeatureDataAccess entityDataAccess = new BusinessFeatureDataAccess(this.Context);

        return entityDataAccess.Save(entity, operatingUserAccountId);
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new BusinessFeature();
    }
    
}
