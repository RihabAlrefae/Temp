using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

namespace EmployeeCoPilot.DataAccess.DataAccess.SupportingDocuments;

public class SupportingDocumentDataAccess : BaseDataAccess
{
    public SupportingDocumentDataAccess(AppDbContext context) : base(context) { }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return Context.SupportingDocuments.FirstOrDefault(x => x.SupportingDocumentID == id);
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        return Context.SupportingDocuments.Select(x => (BaseEntity)x).ToList();
    }


    public List<BaseEntity> GetAllByWorkflowDefinitionBusinessTypeID(int workflowDefinitionBusinessTypeID, int operatingUserAccountId)
    {
        return Context.SupportingDocuments.Where(record => record.WorkflowDefinitionBusinessTypeID == workflowDefinitionBusinessTypeID && record.IsActive == true).ToList<BaseEntity>();

    }

    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            var supportingDocument = entity as SupportingDocument;

            Context.SupportingDocuments.Add(supportingDocument);
        }
        else
        {
            var dbEntity = this.Get(((SupportingDocument)entity).GetIdentity(), operatingUserAccountId) as SupportingDocument;
            if (dbEntity != null)
                CopyToDBRecord(dbEntity, entity);
        }

        return entity;
    }
}

