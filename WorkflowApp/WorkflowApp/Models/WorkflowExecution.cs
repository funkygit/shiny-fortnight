using System;
using System.ComponentModel.DataAnnotations;

namespace WorkflowApp.Models
{
    public class WorkflowExecution
    {
        public int Id { get; set; }

        public int WorkflowId { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        [StringLength(20)]
        public string Status { get; set; } // Running, Completed, Failed

        public string ExecutionData { get; set; } // JSON data of execution results
        public string ErrorMessage { get; set; }

        public virtual Workflow Workflow { get; set; }
    }
}