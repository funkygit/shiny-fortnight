using System.Data.Entity;
using WorkflowApp.Models;

namespace WorkflowApp.Repositories
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<WorkflowExecution> WorkflowExecutions { get; set; }
        public DbSet<VideoCaptureJob> VideoCaptureJobs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workflow>()
                .HasMany(w => w.Executions)
                .WithRequired(e => e.Workflow)
                .HasForeignKey(e => e.WorkflowId);

            base.OnModelCreating(modelBuilder);
        }
    }
}