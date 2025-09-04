using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class PositionLeadershipCompetencyBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public PositionLeadershipCompetencyBusinessLogic() : base() { }
    public PositionLeadershipCompetencyBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new PositionLeadershipCompetencyDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new PositionLeadershipCompetencyDataAccess(Context).GetAll(operatingUserAccountId);

    public List<BaseEntity> GetByPositionID(int positionId, int operatingUserAccountId) => new PositionLeadershipCompetencyDataAccess(Context).GetByPositionID(positionId);

}
