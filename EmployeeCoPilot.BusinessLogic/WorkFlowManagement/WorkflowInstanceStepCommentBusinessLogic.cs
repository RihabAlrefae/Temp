using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement
{
    public class WorkflowInstanceStepCommentBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
    {

        public WorkflowInstanceStepCommentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
            : base(context, businessValidationResults)
        {
        }


        public WorkflowInstanceStepCommentBusinessLogic() : base()
        {
        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            WorkflowInstanceStepCommentDataAccess workflowInstanceStepCommentDataAccess = new WorkflowInstanceStepCommentDataAccess(Context);

            return workflowInstanceStepCommentDataAccess.Get(id, operatingUserAccountId);

        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {

            WorkflowInstanceStepCommentDataAccess workflowInstanceStepCommentDataAccess = new WorkflowInstanceStepCommentDataAccess(Context);

            return workflowInstanceStepCommentDataAccess.GetAll(operatingUserAccountId);

        }

        /// <summary>
        /// Gets instance step comments by workflow instance step ID
        /// </summary>
        /// <param name="workflowInstanceStepId">WorkflowInstanceStepID</param>
        /// <param name="operatingUserAccountId">ID of the user performing the operation</param>
        /// <returns>List of WorkflowInstanceStepComment entities</returns>
        public List<BaseEntity> GetByWorkflowInstanceStepID(int workflowInstanceStepId, int operatingUserAccountId)
        {

            WorkflowInstanceStepCommentDataAccess workflowInstanceStepCommentDataAccess = new WorkflowInstanceStepCommentDataAccess(Context);

            return workflowInstanceStepCommentDataAccess.GetByWorkflowInstanceStepID(workflowInstanceStepId, operatingUserAccountId);

        }


        protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
        {
            WorkflowInstanceStepCommentDataAccess workflowInstanceStepCommentDataAccess = new WorkflowInstanceStepCommentDataAccess(Context);

            return workflowInstanceStepCommentDataAccess.Save(entity, operatingUserAccountId) as WorkflowInstanceStepComment;

        }

        protected override BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
        {
            WorkflowInstanceStepCommentDataAccess entityDataAccess = new WorkflowInstanceStepCommentDataAccess(Context);

            var deletedEntity = entityDataAccess.Delete(entity, operatingUserAccountId) as WorkflowInstanceStepComment;

            return deletedEntity;
        }

        //public WorkflowInstanceStepComment UpdateIsDoneStatus(int WorkflowInstanceStepCommentId, bool isDone, int operatingUserAccountId)
        //{

        //    // Update the status
        //    WorkflowInstanceStepCommentDataAccess entityDataAccess = new WorkflowInstanceStepCommentDataAccess(Context);

        //    WorkflowInstanceStepComment updatedComment = entityDataAccess.UpdateIsDoneStatus(
        //            WorkflowInstanceStepCommentId, isDone, operatingUserAccountId);

        //        return updatedComment;

        //}

        public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
        {
            WorkflowInstanceStepComment WorkflowInstanceStepComment = new WorkflowInstanceStepComment
            {
                IsDone = false,
            };


            return WorkflowInstanceStepComment;
        }

        public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            WorkflowInstanceStepComment workflowInstanceStepComment = null;

            if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
            {
                workflowInstanceStepComment = this.Get(int.Parse(objectId), operatingUserAccountId) as WorkflowInstanceStepComment;
            }
            else
            {
                Dictionary<string, object> additionalData = new Dictionary<string, object>();

                workflowInstanceStepComment = InitializeNewEntity(operatingUserAccountId, additionalData) as WorkflowInstanceStepComment;
            }

            if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
            {
                workflowInstanceStepComment.WorkflowInstanceStepCommentID = int.Parse(objectId);
            }

            UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

            UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT, this.Context, this.BusinessValidationResults);

            uibusinessLogicBaseClass.ConvertToModel(workflowInstanceStepComment, formContent, formCode, objectId, operatingUserAccountId);

            return workflowInstanceStepComment;
        }


        public BaseEntity CreateBusinessEntity()
        {
            return new WorkflowInstanceStepComment();
        }
    }
}
