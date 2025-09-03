using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using WorkflowApp.Models;

namespace WorkflowApp.Repositories
{
    public class WorkflowRepository : Repository<Workflow>, IWorkflowRepository
    {
        private readonly ApplicationDbContext _context;
        public WorkflowRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Workflow> GetActiveWorkflows()
        {
            return DbSet.Where(w => w.IsActive).ToList();
        }

        public Workflow GetWorkflowWithExecutions(int id)
        {
            return DbSet.Include(w => w.Executions)
                       .FirstOrDefault(w => w.Id == id);
        }

        public async Task<IEnumerable<Workflow>> GetAllAsync()
        {
            // Use ToListAsync() instead of ToList()
            return await _context.Workflows.ToListAsync();
        }

        public async Task<Workflow> GetByIdAsync(int id)
        {
            // Use FindAsync() or FirstOrDefaultAsync()
            return await _context.Workflows.FindAsync(id);
        }

        public async Task AddAsync(Workflow workflow)
        {
            // Use AddAsync()
            _context.Workflows.Add(workflow); // Add itself is not always async, SaveChangesAsync is the key
            await Task.CompletedTask; // This is a simple implementation
        }

        public async Task SaveChangesAsync()
        {
            // Use the async version of SaveChanges
            await _context.SaveChangesAsync();
        }
    }

    public class WorkflowExecutionRepository : Repository<WorkflowExecution>, IWorkflowExecutionRepository
    {
        public WorkflowExecutionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<WorkflowExecution> GetExecutionsByWorkflowId(int workflowId)
        {
            return DbSet.Where(e => e.WorkflowId == workflowId)
                       .OrderByDescending(e => e.StartTime)
                       .ToList();
        }

        public WorkflowExecution GetLatestExecution(int workflowId)
        {
            return DbSet.Where(e => e.WorkflowId == workflowId)
                       .OrderByDescending(e => e.StartTime)
                       .FirstOrDefault();
        }
    }
}