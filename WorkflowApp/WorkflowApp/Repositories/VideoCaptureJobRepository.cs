using System.Data.Entity; // For .NET Framework Entity Framework
using System.Linq;
using System.Threading.Tasks;
using WorkflowApp.Models;

namespace WorkflowApp.Repositories
{
    public class VideoCaptureJobRepository : IVideoCaptureJobRepository
    {
        private readonly ApplicationDbContext _context;

        public VideoCaptureJobRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Finds the oldest queued job to process next.
        /// </summary>
        public Task<VideoCaptureJob> GetNextQueuedJobAsync()
        {
            return _context.VideoCaptureJobs
                           .Where(j => j.Status == JobStatus.Queued)
                           .OrderBy(j => j.QueuedDate)
                           .FirstOrDefaultAsync();
        }

        // The method name is now 'AddAsync' and it returns a 'Task'.
        public Task AddAsync(VideoCaptureJob job)
        {
            _context.VideoCaptureJobs.Add(job);
            // Since EF6 'Add' is synchronous, we return a completed task
            // to satisfy the async interface contract.
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}