using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class OrganizationSectionDataAccess : BaseDataAccess
    {
        public OrganizationSectionDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.OrganizationSections.FirstOrDefault(record => record.OrganizationSectionID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.OrganizationSections.ToList<BaseEntity>();
        }

        public List<OrganizationSection> GetByDepartmentID(int OrganizationDepartmentID)
        {
            return Context.OrganizationSections.Where(x => x.OrganizationDepartmentID == OrganizationDepartmentID).ToList();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.OrganizationSections.Add(entity as OrganizationSection);
                Context.SaveChanges();
            }
            else
            {
                OrganizationSection dbEntity = this.Get(((OrganizationSection)entity).OrganizationSectionID, operatingUserAccountId) as OrganizationSection;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}

