using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;

public interface IWorkflowEngine
{
    public BaseEntity? GetInstanceById(int instanceId, int currentUserId);
    public BaseEntity? GetInstanceByStep(BaseEntity step, int operatingUserAccountId);
    public WorkflowInstanceStep? GetActiveStep(int instanceId);
    public WorkflowInstanceStep? GetLastStep(int instanceId, int operatingUserAccountId);
    public WorkflowInstanceStep? GetStep(int stepId, int operatingUserAccountId);
    public BaseEntity PickStep(int id, int operatingUserAccountId);
    public BaseEntity StartWorkingOnStep(int id, int operatingUserAccountId);
    public int StartWorkflowByCode(StartWorkflowContainer startWorkflowContainer, int operatingUserAccountId);
    public WorkflowInstance MoveForward(MoveForwardWorkflowContainer moveForwardWorkflowContainer, int operatingUserAccountId);
    public WorkflowInstance CompleteWorkflow(int instanceId, int operatingUserAccountId);

    public bool SaveAsDraft(MoveForwardWorkflowContainer moveForwardWorkflowContainer, int operatingUserAccountId);

    public WorkflowInstance CancelWorkflow(int instanceId, int operatingUserAccountId);

    public List<BaseEntity>? GetWorkflowInstanceTrail(int instanceId, int operatingUserAccountId);

    public List<BaseEntity>? GetWorkflowInstanceStatusWizard(int instanceId, int operatingUserAccountId);

    public BaseEntity GetWorkflowDefinitionStep(int definitionStepId, int operatingUserAccountId);

    public BaseEntity GetWorkflowInstance(int workflowInstanceId, int operatingUserAccountId);

    public BaseEntity ConvertToWorkflowInstanceModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId);
    BaseEntity GetActiveInstanceByBusinessEntityId(int businessEntityId,string businessTypeCode, int operatingUserAccountId);
    List<BaseEntity>? GetWorkflowInstanceStepComments(int workflowInstanceStepId, int operatingUserAccountId);
    WorkflowInstanceStep? GetLastCompletedStepByInstanceId(int instanceId, int operatingUserAccountId);

}
