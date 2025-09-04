using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowInstanceStepDataAccess : BaseDataAccess
{
    public WorkflowInstanceStepDataAccess(AppDbContext context) : base(context)
    {
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        return Context.WorkflowInstanceSteps.FirstOrDefault(record => record.WorkflowInstanceStepID == id);
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            //New Record
            Context.WorkflowInstanceSteps.Add(entity as WorkflowInstanceStep);
            Context.SaveChanges();
        }
        else
        {
            //Update Record
            WorkflowInstanceStep dbEntity = this.Get(((WorkflowInstanceStep)entity).WorkflowInstanceStepID, operatingUserAccountId) as WorkflowInstanceStep;//Get the record from DB
            if (dbEntity != null)
            {
                //Record is found
                CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
            }
        }
        return entity;
    }

    public BaseEntity? GetActiveStep(int instanceId)
    {
        return Context.WorkflowInstanceSteps
                .Where(s => s.WorkflowInstanceID == instanceId && s.CompletedDate == null && s.TerminatedDate == null)
                .OrderByDescending(s => s.StartDate)
                .FirstOrDefault();
    }


    public BaseEntity? GetInstanceLastStep(int instanceId)
    {
        return Context.WorkflowInstanceSteps
                .Where(s => s.WorkflowInstanceID == instanceId)
                .OrderByDescending(s => s.WorkflowInstanceStepID)
                .FirstOrDefault();
    }

    public int? GetStageSortOrderByStageId(int stageId, int operatingUserAccountId)
    {
        var sortOrder = Context.WorkflowDefinitionStages
    .Where(stage => stage.WorkflowDefinitionStageID == stageId)
    .Select(stage => stage.SortOrder)
    .FirstOrDefault();
        return sortOrder;
    }

    public BaseEntity? GetLastCompletedStepByInstanceId(int instanceId)
    {

        // Find the previous step (completed step with the latest completion date)
        BaseEntity? previousStep = Context.WorkflowInstanceSteps
            .Where(step =>
                step.WorkflowInstanceID == instanceId &&
                //step.WorkflowInstanceStepID != currentStep.WorkflowInstanceStepID &&
                step.CompletedDate != null)
            .OrderByDescending(step => step.CompletedDate)
            .FirstOrDefault();
        return previousStep;
    }
}
