using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class OrganizationCareerPathBusinessLogic : BaseBusinessLogic
{
    public OrganizationCareerPathBusinessLogic() : base() { }
    public OrganizationCareerPathBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new OrganizationCareerPathDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new OrganizationCareerPathDataAccess(Context).GetAll(operatingUserAccountId);

    public List<OrganizationCareerPath> GetBySectionID(int sectionId) => new OrganizationCareerPathDataAccess(Context).GetBySectionID(sectionId);

}
