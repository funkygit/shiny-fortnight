using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Ninject;
using WorkflowApp.App_Start;
using WorkflowApp.Repositories;
using WorkflowApp.Services;

namespace WorkflowApp
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            // Initialize areas
            AreaRegistration.RegisterAllAreas();

            // Register global filters
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            // Register routes
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Register bundles
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Setup dependency injection
            SetupDependencyInjection();

            AutofacConfig.RegisterComponents();
        }

        private void SetupDependencyInjection()
        {
            // Create Ninject kernel
            IKernel kernel = new StandardKernel();

            // Configure bindings
            ConfigureBindings(kernel);

            // Set the dependency resolver
            DependencyResolver.SetResolver(new NinjectDependencyResolver(kernel));
        }

        private void ConfigureBindings(IKernel kernel)
        {
            // Add your bindings here
            kernel.Bind<ApplicationDbContext>().ToSelf().InSingletonScope();
            kernel.Bind<IWorkflowRepository>().To<WorkflowRepository>();
            kernel.Bind<IWorkflowExecutionRepository>().To<WorkflowExecutionRepository>();
        }
    }
}