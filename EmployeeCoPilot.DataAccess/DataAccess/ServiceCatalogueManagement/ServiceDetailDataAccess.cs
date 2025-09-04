using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;

namespace EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement
{
    public class ServiceDetailDataAccess : BaseDataAccess
    {
        public ServiceDetailDataAccess(AppDbContext context) : base(context)
        {
        }
        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ServiceDetails.FirstOrDefault(record => record.ServiceDetailID == id);
        }

        public List<BaseEntity> GetAllByServiceItemIDAndDetailCode(int serviceItemId, string serviceCardDetailCode, int operatingUserAccountId)
        {
            return Context.ServiceDetails.Where(record => record.ServiceCatalogueItemID == serviceItemId && record.DetailTypeCode == serviceCardDetailCode).ToList<BaseEntity>();
        }  

        public List<BaseEntity> GetAllByServiceItemID(int serviceItemId, int operatingUserAccountId)
        {
            return Context.ServiceDetails.Where(record => record.ServiceCatalogueItemID == serviceItemId).ToList<BaseEntity>();
        }

        public void DeleteAllByServiceItemIDAndDetailCode(int serviceItemId, string serviceCardDetailCode, int operatingUserAccountId)
        {
            var serviceDetailsToRemove = Context.ServiceDetails.Where(record => record.ServiceCatalogueItemID == serviceItemId && record.DetailTypeCode == serviceCardDetailCode).ToList();
            Context.ServiceDetails.RemoveRange(serviceDetailsToRemove);
            Context.SaveChanges();
        }



        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.ServiceDetails.Add(entity as ServiceDetail);

                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ServiceDetail dbEntity = this.Get(((ServiceDetail)entity).ServiceDetailID, operatingUserAccountId) as ServiceDetail;//Get the record from DB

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
            ServiceDetail dbEntity = this.Get(((ServiceDetail)entity).ServiceDetailID, operatingUserAccountId) as ServiceDetail;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.ServiceDetails.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }
    
        public bool IsDuplicateServiceDetail(ServiceDetail serviceDetail)
        {
            // Check if this is an update or a new insert
            if (serviceDetail.IsNew)
            {
                // New record, just check if any existing detail has the same ServiceCatalogueItemID and ServiceDetailTypeID
                return Context.ServiceDetails
                    .Any(sd => sd.ServiceCatalogueItemID == serviceDetail.ServiceCatalogueItemID
                              && sd.ServiceDetailTypeID == serviceDetail.ServiceDetailTypeID);
            }
            else
            {
                // Updating an existing record, ignore the current row but check for conflicts
                return Context.ServiceDetails
                    .Any(sd => sd.ServiceCatalogueItemID == serviceDetail.ServiceCatalogueItemID
                              && sd.ServiceDetailTypeID == serviceDetail.ServiceDetailTypeID
                              && sd.ServiceDetailID != serviceDetail.ServiceDetailID);
            }
        }
    }
}
