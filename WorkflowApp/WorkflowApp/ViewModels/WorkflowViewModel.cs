using System.ComponentModel.DataAnnotations;

namespace WorkflowApp.ViewModels
{
    public class WorkflowViewModel
    {
        public int Id { get; set; }

        //[Required]
        //[StringLength(100)]
        public string Name { get; set; }

        //[StringLength(500)]
        public string Description { get; set; }

        public string GraphData { get; set; }
    }
}