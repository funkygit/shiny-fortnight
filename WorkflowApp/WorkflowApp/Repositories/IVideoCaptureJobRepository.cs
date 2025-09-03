using System.Threading.Tasks;
using WorkflowApp.Models;

namespace WorkflowApp.Repositories
{
    public interface IVideoCaptureJobRepository
    {
        Task AddAsync(VideoCaptureJob job);
        Task SaveChangesAsync();
        Task<VideoCaptureJob> GetNextQueuedJobAsync();
    }
}