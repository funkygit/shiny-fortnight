using System.Threading.Tasks;

namespace WorkflowApp.Services
{
    public interface IVideoCaptureJobService
    {
        Task<int> CreateCaptureJobAsync(string streamUrl, int workflowId);
    }
}