using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WorkflowApp.Models
{
    public class Workflow
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string GraphData { get; set; } // JSON data from LiteGraph

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<WorkflowExecution> Executions { get; set; }
    }
}