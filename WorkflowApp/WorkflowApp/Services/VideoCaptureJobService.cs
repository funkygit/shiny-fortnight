using System;
using System.Threading.Tasks;
using WorkflowApp.Models;
using WorkflowApp.Repositories;

namespace WorkflowApp.Services
{
    public class VideoCaptureJobService : IVideoCaptureJobService
    {
        private readonly IVideoCaptureJobRepository _jobRepository;

        public VideoCaptureJobService(IVideoCaptureJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public async Task<int> CreateCaptureJobAsync(string streamUrl, int workflowId)
        {
            var job = new VideoCaptureJob
            {
                WorkflowId = workflowId,
                StreamUrl = streamUrl,
                Status = JobStatus.Queued,
                QueuedDate = DateTime.Now
            };

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            return job.Id;
        }
    }
}