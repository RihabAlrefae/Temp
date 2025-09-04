using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement
{
    public class WorkflowInstanceStepCommentDataAccess : BaseDataAccess
    {
        public WorkflowInstanceStepCommentDataAccess(AppDbContext context) : base(context)
        {
        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.WorkflowInstanceStepComments
                .FirstOrDefault(isc => isc.WorkflowInstanceStepCommentID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            try
            {
                return Context.WorkflowInstanceStepComments
                    .ToList<BaseEntity>();
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"Error in InstanceStepCommentDataAccess.GetAll: {ex.Message}");
                throw;
            }
        }

        public List<BaseEntity> GetByWorkflowInstanceStepID(int workflowInstanceStepId, int operatingUserAccountId)
        {
            return Context.WorkflowInstanceStepComments
                .Where(isc => isc.WorkflowInstanceStepID == workflowInstanceStepId)
                .OrderByDescending(isc => isc.CreationDate)
                .ToList<BaseEntity>();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record
                Context.WorkflowInstanceStepComments.Add(entity as WorkflowInstanceStepComment);
                Context.SaveChanges();
            }
            else
            {
                //Update Record

                WorkflowInstanceStepComment dbEntity = this.Get(((WorkflowInstanceStepComment)entity).GetIdentity(), operatingUserAccountId) as WorkflowInstanceStepComment;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }

        public WorkflowInstanceStepComment UpdateIsDoneStatus(int instanceStepCommentId, bool isDone, int operatingUserAccountId)
        {
            try
            {
                WorkflowInstanceStepComment instanceStepComment = Context.WorkflowInstanceStepComments
                    .FirstOrDefault(isc => isc.WorkflowInstanceStepCommentID == instanceStepCommentId);

                if (instanceStepComment == null)
                {
                    throw new Exception($"InstanceStepComment with ID {instanceStepCommentId} not found");
                }

                instanceStepComment.IsDone = isDone;

                return instanceStepComment;
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"Error in InstanceStepCommentDataAccess.UpdateIsDoneStatus: {ex.Message}");
                throw;
            }
        }

        public override BaseEntity Delete(BaseEntity entity, int operatingUserAccountId)
        {
            WorkflowInstanceStepComment dbEntity = this.Get(((WorkflowInstanceStepComment)entity).WorkflowInstanceStepCommentID, operatingUserAccountId) as WorkflowInstanceStepComment;//Get the record from DB

            if (dbEntity != null)
            {
                //record is found

                this.Context.WorkflowInstanceStepComments.Remove(dbEntity);//Remove the record from the data set

                this.Context.SaveChanges();
            }

            return dbEntity;
        }
    }
}

