//using System;
//using System.Web;
//using Microsoft.Web.Infrastructure.DynamicModuleHelper;
//using Ninject;
//using Ninject.Web.Common;
//using Ninject.Web.Common.WebHost;
//using WorkflowApp.Repositories;

//[assembly: WebActivatorEx.PreApplicationStartMethod(typeof(WorkflowApp.App_Start.NinjectWebCommon), "Start")]
//[assembly: WebActivatorEx.ApplicationShutdownMethod(typeof(WorkflowApp.App_Start.NinjectWebCommon), "Stop")]

//namespace WorkflowApp.App_Start
//{
//    public static class NinjectWebCommon
//    {
//        private static readonly Bootstrapper bootstrapper = new Bootstrapper();

//        public static void Start()
//        {
//            DynamicModuleUtility.RegisterModule(typeof(OnePerRequestHttpModule));
//            DynamicModuleUtility.RegisterModule(typeof(NinjectHttpModule));
//            bootstrapper.Initialize(CreateKernel);
//        }

//        public static void Stop()
//        {
//            bootstrapper.ShutDown();
//        }

//        private static IKernel CreateKernel()
//        {
//            var kernel = new StandardKernel();
//            try
//            {
//                kernel.Bind<Func<IKernel>>().ToMethod(ctx => () => new Bootstrapper().Kernel);
//                kernel.Bind<IHttpModule>().To<HttpApplicationInitializationHttpModule>();

//                RegisterServices(kernel);
//                return kernel;
//            }
//            catch
//            {
//                kernel.Dispose();
//                throw;
//            }
//        }

//        private static void RegisterServices(IKernel kernel)
//        {
//            kernel.Bind<ApplicationDbContext>().ToSelf().InRequestScope();
//            kernel.Bind<IWorkflowRepository>().To<WorkflowRepository>();
//            kernel.Bind<IWorkflowExecutionRepository>().To<WorkflowExecutionRepository>();

//            // Add other bindings here as needed
//        }
//    }
//}