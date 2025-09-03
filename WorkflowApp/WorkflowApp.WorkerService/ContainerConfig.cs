using Autofac;
using WorkflowApp.Repositories;

namespace WorkflowApp.WorkerService
{
    public static class ContainerConfig
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            // Register your DbContext
            builder.RegisterType<ApplicationDbContext>().InstancePerLifetimeScope();

            // Register repositories
            builder.RegisterType<VideoCaptureJobRepository>().As<IVideoCaptureJobRepository>().InstancePerLifetimeScope();

            // Register the main job processor class
            builder.RegisterType<JobProcessor>().AsSelf();

            return builder.Build();
        }
    }
}