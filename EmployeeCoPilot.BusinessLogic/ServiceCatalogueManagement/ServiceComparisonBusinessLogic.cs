using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;

public class ServiceComparisonBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{

    public ServiceComparisonBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }                   
    public ServiceComparisonBusinessLogic() : base() { }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        ServiceComparisonDataAccess entityDataAccess = new ServiceComparisonDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public List<BaseEntity> GetByInstanceId(int instanceId, int operatingUserAccountId)
    {
        ServiceComparisonDataAccess entityDataAccess = new ServiceComparisonDataAccess(Context);

        return entityDataAccess.GetByInstanceId(instanceId, operatingUserAccountId);
    }  

    public BaseEntity GetByServiceId(int serviceId, int operatingUserAccountId)
    {
        ServiceComparisonDataAccess entityDataAccess = new ServiceComparisonDataAccess(Context);

        return entityDataAccess.GetByServiceId(serviceId, operatingUserAccountId);
    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        ServiceDetail serviceDetail = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            serviceDetail = this.Get(int.Parse(objectId), operatingUserAccountId) as ServiceDetail;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            serviceDetail = InitializeNewEntity(operatingUserAccountId, additionalData) as ServiceDetail;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            serviceDetail.ServiceDetailID = int.Parse(objectId);
        }

        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(serviceDetail, formContent, formCode, objectId, operatingUserAccountId);

        return serviceDetail;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        ServiceComparisonDataAccess entityDataAccess = new ServiceComparisonDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as ServiceComparison;

        return createdEntity;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new ServiceComparison();
    }
}
