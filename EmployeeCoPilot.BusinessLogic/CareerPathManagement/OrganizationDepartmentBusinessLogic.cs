using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class OrganizationDepartmentBusinessLogic : BaseBusinessLogic
{
    public OrganizationDepartmentBusinessLogic() : base() { }
    public OrganizationDepartmentBusinessLogic(AppDbContext context, List<BusinessValidationResult> results) : base(context, results) { }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new OrganizationDepartmentDataAccess(Context).Get(id, operatingUserAccountId);
    public override List<BaseEntity> GetAll(int operatingUserAccountId) => new OrganizationDepartmentDataAccess(Context).GetAll(operatingUserAccountId);

    public List<OrganizationDepartment> GetBySectorID(int sectorId) => new OrganizationDepartmentDataAccess(Context).GetBySectorID(sectorId);
    public BaseEntity GetDepartmentBySectionID(int sectionId, int operatingUserAccountId) => new OrganizationDepartmentDataAccess(Context).GetBySectionId(sectionId,operatingUserAccountId);
    public List<LookupContainer> GetAllDepartments(int operatingUserAccountId)
    {
        List<LookupContainer> lookupContainers = new List<LookupContainer>();

        var baseEntities = this.Context.OrganizationDepartments.ToList<BaseEntity>();
        foreach (var entity in baseEntities)
        {
            lookupContainers.Add(new LookupContainer
            {
                Text = ((OrganizationDepartment)entity).DepartmentNameArabic,
                TextEnglish = ((OrganizationDepartment)entity).DepartmentNameEnglish,
                Value = ((OrganizationDepartment)entity).GetIdentity().ToString(),
                Code = ((OrganizationDepartment)entity).OrganizationDepartmentID.ToString()
            });
        }
        return lookupContainers;
    }

}