using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class OrganizationDepartmentDataAccess : BaseDataAccess
    {
        public OrganizationDepartmentDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.OrganizationDepartments.FirstOrDefault(record => record.OrganizationDepartmentID == id);
        } 

        public BaseEntity GetBySectionId(int sectionId, int operatingUserAccountId)
        {
            OrganizationSection organizationSection = Context.OrganizationSections.FirstOrDefault(record => record.OrganizationSectionID == sectionId);
            if (organizationSection != null)
            {
                return Context.OrganizationDepartments.FirstOrDefault(record => record.OrganizationDepartmentID == organizationSection.OrganizationDepartmentID);

            }
            return null;
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.OrganizationDepartments.ToList<BaseEntity>();
        }

        public List<OrganizationDepartment> GetBySectorID(int OrganizationSectorID)
        {
            return Context.OrganizationDepartments.Where(x => x.OrganizationSectorID == OrganizationSectorID).ToList();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.OrganizationDepartments.Add(entity as OrganizationDepartment);
                Context.SaveChanges();
            }
            else
            {
                OrganizationDepartment dbEntity = this.Get(((OrganizationDepartment)entity).OrganizationDepartmentID, operatingUserAccountId) as OrganizationDepartment;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

