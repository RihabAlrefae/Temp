using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;

public class InspectionCriteriaConfigurationBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public InspectionCriteriaConfigurationBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    { }

    public InspectionCriteriaConfigurationBusinessLogic() : base() {}

    public List<BaseEntity> GetInspectionCriteriaConfigurationsByInspectionCategoryIDs(int[] inspectionCriteriaCategoriesIDs)
    {
        var inspectionCriteriaConfigurationDataAccess = new InspectionCriteriaConfigurationDataAccess(Context);

        return inspectionCriteriaConfigurationDataAccess.GetInspectionCriteriaConfigurationsByInspectionCategoryIDs(inspectionCriteriaCategoriesIDs);
    }

    public List<InspectionCriteriaConfiguration> GetInspectionCriteriaConfigurationsByIds(int[] ids)
    {
        var inspectionCriteriaConfigurationDataAccess = new InspectionCriteriaConfigurationDataAccess(Context);
        return inspectionCriteriaConfigurationDataAccess.GetInspectionCriteriaConfigurationsByIds(ids);
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        var inspectionCriteriaConfiguration = new InspectionCriteriaConfiguration();
        return inspectionCriteriaConfiguration;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }
    
}
