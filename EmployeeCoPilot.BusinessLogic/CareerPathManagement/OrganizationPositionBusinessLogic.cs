using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class OrganizationPositionBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public OrganizationPositionBusinessLogic() : base() { }
    public OrganizationPositionBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new OrganizationPositionDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new OrganizationPositionDataAccess(Context).GetAll(operatingUserAccountId);

    public List<BaseEntity> GetByCareerPathID(int pathId, int operatingUserAccountId) => new OrganizationPositionDataAccess(Context).GetByCareerPathID(pathId);

}
