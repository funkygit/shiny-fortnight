using System.Collections.Generic;
using System.Threading.Tasks;
using WorkflowApp.Models;

namespace WorkflowApp.Repositories
{
    public interface IWorkflowRepository : IRepository<Workflow>
    {
        IEnumerable<Workflow> GetActiveWorkflows();
        Workflow GetWorkflowWithExecutions(int id);

        // CHANGED: From IEnumerable<Workflow> to Task<IEnumerable<Workflow>>
        Task<IEnumerable<Workflow>> GetAllAsync();

        // CHANGED: From Workflow to Task<Workflow>
        Task<Workflow> GetByIdAsync(int id);

        // CHANGED: From void to Task
        Task AddAsync(Workflow workflow);

        // CHANGED: From void/int to Task
        Task SaveChangesAsync();
    }

    public interface IWorkflowExecutionRepository : IRepository<WorkflowExecution>
    {
        IEnumerable<WorkflowExecution> GetExecutionsByWorkflowId(int workflowId);
        WorkflowExecution GetLatestExecution(int workflowId);
    }
}