using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class PositionRequiredSkillBusinessLogic : BaseBusinessLogic ,IBusinessEntityFactory
{
    public PositionRequiredSkillBusinessLogic() : base() { }
    public PositionRequiredSkillBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new PositionRequiredSkillDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new PositionRequiredSkillDataAccess(Context).GetAll(operatingUserAccountId);

    public List<BaseEntity> GetByPositionID(int positionId, int operatingUserAccountId) => new PositionRequiredSkillDataAccess(Context).GetByPositionID(positionId);

}
