using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class OrganizationSectorBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    public OrganizationSectorBusinessLogic() : base()
    {

    }

    public OrganizationSectorBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override BaseEntity Get(int id, int operatingUserAccountId) => new OrganizationSectorDataAccess(Context).Get(id, operatingUserAccountId);

    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        BaseEntityList businessTaskList = new BaseEntityList();

        businessTaskList.List = this.GetOrganizationHierarchyTree(Context);

        return businessTaskList;
    }
    public List<BaseEntity> GetOrganizationHierarchyTree(AppDbContext context)
    {
        var sectors = context.OrganizationSectors.ToList();
        var departments = context.OrganizationDepartments.ToList();
        var sections = context.OrganizationSections.ToList();
        var careerPaths = context.OrganizationCareerPaths.ToList();

        var result = new List<BaseEntity>();

        foreach (var sector in sectors)
        {
            var sectorViewModel = new OrganizationSector
            {
                OrganizationSectorID = sector.OrganizationSectorID,
                SectorNameArabic = sector.SectorNameArabic,
                SectorNameEnglish = sector.SectorNameEnglish,
                Departments = new List<OrganizationDepartment>()
            };

            var sectorDepartments = departments.Where(d => d.OrganizationSectorID == sector.OrganizationSectorID).ToList();

            foreach (var department in sectorDepartments)
            {
                var departmentViewModel = new OrganizationDepartment
                {
                    OrganizationDepartmentID = department.OrganizationDepartmentID,
                    DepartmentNameArabic = department.DepartmentNameArabic,
                    DepartmentNameEnglish = department.DepartmentNameEnglish,
                    Sections = new List<OrganizationSection>()
                };

                var departmentSections = sections.Where(s => s.OrganizationDepartmentID == department.OrganizationDepartmentID).ToList();

                foreach (var section in departmentSections)
                {
                    var sectionViewModel = new OrganizationSection
                    {
                        OrganizationSectionID = section.OrganizationSectionID,
                        SectionNameArabic = section.SectionNameArabic,
                        SectionNameEnglish = section.SectionNameEnglish,
                        CareerPaths = new List<OrganizationCareerPath>()
                    };

                    var sectionCareerPaths = careerPaths.Where(c => c.OrganizationSectionID == section.OrganizationSectionID).ToList();

                    foreach (var careerPath in sectionCareerPaths)
                    {
                        var careerPathViewModel = new OrganizationCareerPath
                        {
                            OrganizationCareerPathID = careerPath.OrganizationCareerPathID,
                            CareerPathNameArabic = careerPath.CareerPathNameArabic,
                            CareerPathNameEnglish = careerPath.CareerPathNameEnglish
                        };

                        sectionViewModel.CareerPaths.Add(careerPathViewModel);
                    }

                    departmentViewModel.Sections.Add(sectionViewModel);
                }

                sectorViewModel.Departments.Add(departmentViewModel);
            }

            result.Add(sectorViewModel);
        }

        return result;
    }

}
