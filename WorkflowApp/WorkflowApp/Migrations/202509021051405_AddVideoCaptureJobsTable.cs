namespace WorkflowApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVideoCaptureJobsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.VideoCaptureJobs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WorkflowId = c.Int(nullable: false),
                        StreamUrl = c.String(),
                        Status = c.Int(nullable: false),
                        OutputImageUrl = c.String(),
                        ErrorMessage = c.String(),
                        QueuedDate = c.DateTime(nullable: false),
                        StartedProcessingDate = c.DateTime(),
                        CompletedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.VideoCaptureJobs");
        }
    }
}
