using Microsoft.AspNet.SignalR.Client;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using WorkflowApp.Models;
using WorkflowApp.Repositories;

namespace WorkflowApp.WorkerService
{
    public class JobProcessor
    {
        private readonly IVideoCaptureJobRepository _jobRepository;

        public JobProcessor(IVideoCaptureJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public async Task ProcessJobAsync()
        {
            var jobToProcess = await _jobRepository.GetNextQueuedJobAsync();
            if (jobToProcess == null)
            {
                return; // No job to process, exit quietly.
            }

            try
            {
                // 1. Update status to Processing
                jobToProcess.Status = JobStatus.Processing;
                jobToProcess.StartedProcessingDate = DateTime.Now;
                await _jobRepository.SaveChangesAsync();

                // 2. Execute the FFmpeg process
                string imagePath = Path.Combine("C:\\Captures", $"capture_{jobToProcess.Id}.jpg"); // Ensure this folder exists and has write permissions
                bool success = CaptureFrameWithFfmpeg(jobToProcess.StreamUrl, imagePath);

                // 3. Update job with the final result
                if (success)
                {
                    jobToProcess.Status = JobStatus.Completed;
                    jobToProcess.OutputImageUrl = $"/Content/captures/capture_{jobToProcess.Id}.jpg";
                }
                else
                {
                    jobToProcess.Status = JobStatus.Failed;
                    jobToProcess.ErrorMessage = "FFmpeg process failed or timed out.";
                }
                jobToProcess.CompletedDate = DateTime.Now;
                await _jobRepository.SaveChangesAsync();

                // 4. Notify the client via SignalR
                await NotifyClientViaSignalR(jobToProcess);
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., to the Windows Event Log)
                EventLog.WriteEntry("Application", $"Error processing Job ID {jobToProcess.Id}: {ex.Message}", EventLogEntryType.Error);

                // Update job as failed
                jobToProcess.Status = JobStatus.Failed;
                jobToProcess.ErrorMessage = ex.Message;
                await _jobRepository.SaveChangesAsync();
            }
        }

        private bool CaptureFrameWithFfmpeg(string streamUrl, string outputPath)
        {
            string ffmpegArgs = $"-y -rtsp_transport tcp -i \"{streamUrl}\" -vframes 1 -q:v 2 \"{outputPath}\"";
            try
            {
                using (var process = new Process())
                {
                    // This is where you specify the program to run.
                    process.StartInfo.FileName = @"C:\ffmpeg\bin\ffmpeg.exe"; // Assumes ffmpeg is in your system's PATH

                    process.StartInfo.Arguments = ffmpegArgs;
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.CreateNoWindow = true;
                    process.StartInfo.RedirectStandardError = true;

                    process.Start();
                    string errorOutput = process.StandardError.ReadToEnd();
                    process.WaitForExit(20000); // 20-second timeout

                    if (process.ExitCode == 0 && File.Exists(outputPath))
                    {
                        return true;
                    }
                    else
                    {
                        EventLog.WriteEntry("Application", $"FFmpeg failed. Exit Code: {process.ExitCode}. Error: {errorOutput}", EventLogEntryType.Warning);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("Application", $"Exception running FFmpeg: {ex.Message}", EventLogEntryType.Error);
                return false;
            }
        }

        private async Task NotifyClientViaSignalR(VideoCaptureJob job)
        {
            var webAppUrl = ConfigurationManager.AppSettings["WebAppUrl"];
            var hubConnection = new HubConnection(webAppUrl); // URL for the web app
            IHubProxy hubProxy = hubConnection.CreateHubProxy("WorkflowHub");

            try
            {
                await hubConnection.Start();
                await hubProxy.Invoke("NotifyCaptureComplete",
                    job.Id,
                    job.Status == JobStatus.Completed,
                    job.OutputImageUrl,
                    job.ErrorMessage);
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("Application", $"SignalR notification failed for Job ID {job.Id}: {ex.Message}", EventLogEntryType.Error);
            }
            finally
            {
                hubConnection.Stop();
            }
        }
    }
}