using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class OrganizationSectionBusinessLogic : BaseBusinessLogic
{
    public OrganizationSectionBusinessLogic() : base() { }
    public OrganizationSectionBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new OrganizationSectionDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new OrganizationSectionDataAccess(Context).GetAll(operatingUserAccountId);

    public List<OrganizationSection> GetByDepartmentID(int departmentId) => new OrganizationSectionDataAccess(Context).GetByDepartmentID(departmentId);

}
