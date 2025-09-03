using Autofac;
using System;
using System.Configuration;
using System.Diagnostics;
using System.ServiceProcess;
using System.Timers;

namespace WorkflowApp.WorkerService
{
    public partial class WorkflowProcessorService : ServiceBase
    {
        private Timer _timer;
        private IContainer _container;

        public WorkflowProcessorService()
        {
        }

        protected override void OnStart(string[] args)
        {
            // Configure DI container
            _container = ContainerConfig.Configure();

            // Configure and start the timer
            var intervalSeconds = int.Parse(ConfigurationManager.AppSettings["PollingIntervalSeconds"]);
            _timer = new Timer(intervalSeconds * 1000); // Interval in milliseconds
            _timer.Elapsed += OnTimerElapsed;
            _timer.Start();
        }

        private async void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                // Create a scope for the job processing task
                using (var scope = _container.BeginLifetimeScope())
                {
                    var processor = scope.Resolve<JobProcessor>();
                    await processor.ProcessJobAsync();
                }
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., to Windows Event Log)
                EventLog.WriteEntry("WorkflowApp.WorkerService", ex.ToString(), EventLogEntryType.Error);
            }
        }

        protected override void OnStop()
        {
            _timer?.Stop();
            _container?.Dispose();
        }
    }
}