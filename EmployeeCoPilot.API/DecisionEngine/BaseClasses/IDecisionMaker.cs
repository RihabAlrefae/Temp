using EmployeeCoPilot.API.Models;
using System.Data;

namespace EmployeeCoPilot.API.DecisionEngine.BaseClasses
{
    public interface IDecisionMaker
    {

        public string MakeDecision(DecisionDefinition decisionDefinition, DataTable dataTable);
    }
}
