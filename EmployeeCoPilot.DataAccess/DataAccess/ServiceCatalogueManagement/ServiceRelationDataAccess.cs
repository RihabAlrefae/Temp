using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;

namespace EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement
{
    public class ServiceRelationDataAccess : BaseDataAccess
    {
        public ServiceRelationDataAccess(AppDbContext context) : base(context)
        {
        }
        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ServiceRelations.FirstOrDefault(record => record.ServiceRelationID == id);
        }

        public List<BaseEntity> GetAllByServiceItemID(int serviceItemId, int operatingUserAccountId)
        {
            return Context.ServiceRelations.Where(record => record.ServiceCatalogueItemID == serviceItemId).ToList<BaseEntity>();
        }

        public void DeleteAllByServiceItemID(int serviceItemId, int operatingUserAccountId)
        {
            var details = Context.ServiceRelations.Where(record => record.ServiceCatalogueItemID == serviceItemId).ToList();
            Context.ServiceRelations.RemoveRange(details);
            Context.SaveChanges();
        }



        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.ServiceRelations.Add(entity as ServiceRelation);

                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ServiceRelation dbEntity = this.Get(((ServiceRelation)entity).ServiceRelationID, operatingUserAccountId) as ServiceRelation;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }

        public override BaseEntity Delete(BaseEntity entity, int operatingUserAccountId)
        {
            ServiceRelation dbEntity = this.Get(((ServiceRelation)entity).ServiceRelationID, operatingUserAccountId) as ServiceRelation;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.ServiceRelations.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }

        public bool IsDuplicateServiceDetail(ServiceRelation serviceRelation)
        {
            // Check if this is an update or a new insert
            if (serviceRelation.IsNew)
            {
                // New record, just check if any existing detail has the same ServiceCatalogueItemID and ServiceDetailTypeID
                return Context.ServiceRelations
                    .Any(sd => sd.ServiceCatalogueItemID == serviceRelation.ServiceCatalogueItemID
                              && sd.RelatedServiceCatalogueItemID == serviceRelation.RelatedServiceCatalogueItemID);
            }
            else
            {
                // Updating an existing record, ignore the current row but check for conflicts
                return Context.ServiceRelations
                    .Any(sd => sd.ServiceCatalogueItemID == serviceRelation.ServiceCatalogueItemID
                              && sd.RelatedServiceCatalogueItemID == serviceRelation.RelatedServiceCatalogueItemID
                              && sd.ServiceRelationID != serviceRelation.ServiceRelationID);
            }
        }
    }
}
