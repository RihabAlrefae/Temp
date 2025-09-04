using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class PositionBehavioralCompetencyBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public PositionBehavioralCompetencyBusinessLogic() : base() { }
    public PositionBehavioralCompetencyBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new PositionBehavioralCompetencyDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new PositionBehavioralCompetencyDataAccess(Context).GetAll(operatingUserAccountId);

    public List<BaseEntity> GetByPositionID(int positionId, int operatingUserAccountId) => new PositionBehavioralCompetencyDataAccess(Context).GetByPositionID(positionId);

}
