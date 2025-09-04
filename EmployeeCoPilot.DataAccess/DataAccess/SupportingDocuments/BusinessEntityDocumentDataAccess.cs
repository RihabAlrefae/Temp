using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

namespace EmployeeCoPilot.DataAccess.DataAccess.SupportingDocuments;

public class BusinessEntityDocumentDataAccess : BaseDataAccess
{
    public BusinessEntityDocumentDataAccess(AppDbContext context) : base(context) { }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return Context.BusinessEntityDocuments.FirstOrDefault(x => x.BusinessEntityDocumentID == id);
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        return Context.BusinessEntityDocuments.Select(x => (BaseEntity)x).ToList();
    }
    public List<BusinessEntityDocument> GetByBusinessEntityAndSupportingLookupID(int businessEntityID, int supportingDocLookupID, int operatingUserAccountId) // no need to send business type cause we are fetching by supportingDocLookupID
    {
        return Context.BusinessEntityDocuments.Where(record =>  record.BusinessEntityID == businessEntityID &&
                                                                record.SupportingDocumentID == supportingDocLookupID &&
                                                                record.IsActive == true).ToList();
    }

    public List<BaseEntity> GetByBusinessEntityID(int businessEntityID, string businessTypeCode, int operatingUserAccountId)
    {
        return Context.VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS.Where(record => record.BusinessEntityID == businessEntityID && record.IsActive == true && record.BusinessTypeCode == businessTypeCode).ToList<BaseEntity>();
    }





    public void DeleteByBusinessEntityID(int businessEntityID, string businessTypeCode, int operatingUserAccountId)
    {
        var details = Context.BusinessEntityDocuments.Where(record => record.BusinessEntityID == businessEntityID && record.BusinessTypeCode == businessTypeCode).ToList();
        Context.BusinessEntityDocuments.RemoveRange(details);
        Context.SaveChanges();
    }


    public override BaseEntity Delete(BaseEntity entity, int operatingUserAccountId)
    {
        BusinessEntityDocument dbEntity = this.Get(((BusinessEntityDocument)entity).BusinessEntityDocumentID, operatingUserAccountId) as BusinessEntityDocument;//Get the record from DB

        if (dbEntity != null)
        {
            //record is found

            this.Context.BusinessEntityDocuments.Remove(dbEntity);//Remove the record from the data set

            this.Context.SaveChanges();
        }

        return dbEntity;
    }

    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            var businessEntity = entity as BusinessEntityDocument;

            Context.BusinessEntityDocuments.Add(businessEntity);
        }
        else
        {
            var dbEntity = this.Get(((BusinessEntityDocument)entity).GetIdentity(), operatingUserAccountId) as BusinessEntityDocument;
            if (dbEntity != null)
                CopyToDBRecord(dbEntity, entity);
        }

        return entity;
    }

}
