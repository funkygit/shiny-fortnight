using Autofac;
using Autofac.Integration.Mvc;
using System.Reflection;
using System.Web.Mvc;
using WorkflowApp.Repositories; // Your Repositories namespace
using WorkflowApp.Services;     // Your Services namespace

namespace WorkflowApp.App_Start
{
    public class AutofacConfig
    {
        public static void RegisterComponents()
        {
            var builder = new ContainerBuilder();

            // 1. Register your DbContext
            builder.RegisterType<ApplicationDbContext>().InstancePerRequest();

            // 2. Register your repositories
            builder.RegisterType<WorkflowRepository>().As<IWorkflowRepository>().InstancePerRequest();
            builder.RegisterType<WorkflowExecutionRepository>().As<IWorkflowExecutionRepository>().InstancePerRequest();
            builder.RegisterType<VideoCaptureJobRepository>().As<IVideoCaptureJobRepository>().InstancePerRequest();

            // 3. Register your services
            builder.RegisterType<VideoCaptureJobService>().As<IVideoCaptureJobService>().InstancePerRequest();

            // 4. Register your controllers
            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            // Build the container
            var container = builder.Build();

            // 5. Set the MVC dependency resolver to use Autofac
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}