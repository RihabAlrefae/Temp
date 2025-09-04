using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.DataAccess.DataAccess.CareerPathsManagement
{
    public class OrganizationSectorDataAccess : BaseDataAccess
    {
        public OrganizationSectorDataAccess(AppDbContext context) : base(context) { }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.OrganizationSectors.FirstOrDefault(record => record.OrganizationSectorID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.OrganizationSectors.ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                Context.OrganizationSectors.Add(entity as OrganizationSector);
                Context.SaveChanges();
            }
            else
            {
                OrganizationSector dbEntity = this.Get(((OrganizationSector)entity).OrganizationSectorID, operatingUserAccountId) as OrganizationSector;
                if (dbEntity != null)
                {
                    CopyToDBRecord(dbEntity, entity);
                }
            }
            return entity;
        }
    }
}
