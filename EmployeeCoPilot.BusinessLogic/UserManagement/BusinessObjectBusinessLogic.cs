using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessObjectBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessObjectBusinessLogic() : base()
    {

    }

    public BusinessObjectBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessObjectDataAccess entityDataAccess = new BusinessObjectDataAccess(this.Context);

        return entityDataAccess.Get(id, 1);
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        BusinessObjectDataAccess entityDataAccess = new BusinessObjectDataAccess(this.Context);

        return entityDataAccess.GetAll(operatingUserAccountId);
    }


    public BaseEntity GetByBusinessObjectCode(string code, int operatingUserAccountId)
    {
        List<BaseEntity> list = this.GetAll(operatingUserAccountId).ToList();

        foreach (BaseEntity baseEntity in list)
        {
            if (((BusinessObject)baseEntity).BusinessObjectCode == code)
            {
                return baseEntity;
            }
        }

        return null;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessObjectDataAccess entityDataAccess = new BusinessObjectDataAccess(this.Context);

        return entityDataAccess.Save(entity, operatingUserAccountId);
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new BusinessFeature();
    }

}
