using EmployeeCoPilot.BusinessLogic.BaseClasses;

using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.UserManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;

public class BusinessObjectFeatureBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public BusinessObjectFeatureBusinessLogic() : base()
    {

    }

    public BusinessObjectFeatureBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        BusinessObjectFeatureDataAccess entityDataAccess = new BusinessObjectFeatureDataAccess(this.Context);

        return entityDataAccess.Get(id, 1);
    }

    public List<BusinessObjectFeature> GetAllByBusinessObjectId(int businessObjectId, int operatingUserAccountId)
    {
        List<BaseEntity> list = this.GetAll(operatingUserAccountId).ToList();

        List<BusinessObjectFeature> businessObjectFeatures = new List<BusinessObjectFeature>();

        foreach (BusinessObjectFeature baseEntity in list)
        {
            if (baseEntity.BusinessObjectID == businessObjectId)
            {
                businessObjectFeatures.Add(baseEntity);
            }
        }

        return businessObjectFeatures;
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        BusinessObjectFeatureDataAccess entityDataAccess = new BusinessObjectFeatureDataAccess(this.Context);

        return entityDataAccess.GetAll(operatingUserAccountId);
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessObjectFeatureDataAccess entityDataAccess = new BusinessObjectFeatureDataAccess(this.Context);

        return entityDataAccess.Save(entity, operatingUserAccountId);
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new BusinessObjectFeature();
    }
    
}
