using System;

namespace WorkflowApp.Models
{
    public enum JobStatus
    {
        Queued,
        Processing,
        Completed,
        Failed
    }

    public class VideoCaptureJob
    {
        public int Id { get; set; }
        public int WorkflowId { get; set; }
        public string StreamUrl { get; set; }
        public JobStatus Status { get; set; }
        public string OutputImageUrl { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime QueuedDate { get; set; }
        public DateTime? StartedProcessingDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}