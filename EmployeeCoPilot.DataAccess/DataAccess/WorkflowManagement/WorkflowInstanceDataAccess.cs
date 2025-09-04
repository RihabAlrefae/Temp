using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowInstanceDataAccess : BaseDataAccess
{

    public WorkflowInstanceDataAccess(AppDbContext context) : base(context)
    {
    }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return Context.WorkflowInstances.FirstOrDefault(record => record.WorkflowInstanceID == id);
    }

    public BaseEntity? GetActiveInstanceByBusinessEntityId(int businessEntityId, string? businessTypeCode, int operatingUserAccountId)
    {
        return (from instance in Context.WorkflowInstances
                join wfdbt in Context.WorkflowDefinitionBusinessTypes on instance.WorkflowDefinitionBusinessTypeID equals wfdbt.WorkflowDefinitionBusinessTypeID
                join wfbt in Context.WorkflowBusinessTypes on wfdbt.WorkflowBusinessTypeID equals wfbt.WorkflowBusinessTypeID
                where instance.BusinessEntityID == businessEntityId
                      && instance.WorkflowStatusID == 1
                      && wfbt.Code == businessTypeCode
                select instance).FirstOrDefault();
    }

    public List<WorkflowInstanceStatusWizardStoredProcedureResult> GetInstanceStatusWizard(int instanceId)
    {
        try
        {
            var sql = @"EXEC GerWorkflowInstanceStatusWizard @InstanceId";

            var parameters = new List<SqlParameter>
        {
            new SqlParameter("@InstanceId", instanceId),
        };

            return Context.Set<WorkflowInstanceStatusWizardStoredProcedureResult>()
               .FromSqlRaw(sql, parameters.ToArray())
               .ToList();
        }
        catch (Exception ex)
        {
            return new List<WorkflowInstanceStatusWizardStoredProcedureResult>();
        }

    }

    public List<WorkflowInstanceStep> GetInstanceSteps(int instanceId)
    {
        return Context.WorkflowInstanceSteps
            .Where(s => s.WorkflowInstanceID == instanceId)
            .OrderBy(s => s.CreationDate)
            .ToList();
    }

    public List<VW_SERVICE_CATALOGUE_REQUEST_TRAIL> GetInstanceTrail(int instanceId)
    {
        return Context.VW_SERVICE_CATALOGUE_REQUEST_TRAIL.Where(s => s.WorkflowInstanceID == instanceId)
                                                         .OrderByDescending(s => s.WorkflowInstanceStepID)
                                                         .ToList();
    }

    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            //New Record
            Context.WorkflowInstances.Add(entity as WorkflowInstance);
            Context.SaveChanges();
        }
        else
        {
            //Update Record

            WorkflowInstance dbEntity = this.Get(((WorkflowInstance)entity).GetIdentity(), operatingUserAccountId) as WorkflowInstance;//Get the record from DB

            if (dbEntity != null)
            {
                //Record is found
                CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
            }
        }

        return entity;
    }

    public int CreateInstance(BaseEntity instance, int operatingUserAccountId)
    {
        this.SaveForReal(instance, operatingUserAccountId);
        WorkflowInstance workflowInstance = instance as WorkflowInstance;

        return workflowInstance.WorkflowInstanceID;
    }

    public void CompleteInstance(BaseEntity instance, int operatingUserAccountId)
    {
        this.SaveForReal(instance, operatingUserAccountId);
    }

    public int GetInstanceStatusByCode(string instanceStatusCode) 
    {
        return Context.WorkflowStatuses.Where(s => s.Code == instanceStatusCode && s.IsActive).Select(s => s.WorkflowStatusID).FirstOrDefault();

    }

}

