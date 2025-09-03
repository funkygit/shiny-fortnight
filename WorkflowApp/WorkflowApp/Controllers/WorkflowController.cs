using Microsoft.AspNet.SignalR;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using WorkflowApp.Hubs;
using WorkflowApp.Models;
using WorkflowApp.Repositories;
using WorkflowApp.Services; // NEW: Using the services namespace
using WorkflowApp.ViewModels;

namespace WorkflowApp.Controllers
{
    public class WorkflowController : Controller
    {
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IWorkflowExecutionRepository _executionRepository;
        private readonly IVideoCaptureJobService _jobService; // NEW: Injected job service

        // UPDATED: Constructor now includes the new service
        public WorkflowController(
            IWorkflowRepository workflowRepository,
            IWorkflowExecutionRepository executionRepository,
            IVideoCaptureJobService jobService)
        {
            _workflowRepository = workflowRepository;
            _executionRepository = executionRepository;
            _jobService = jobService;
        }

        public async Task<ActionResult> Index()
        {
            var workflows = await _workflowRepository.GetAllAsync();
            return View(workflows);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(WorkflowViewModel model)
        {
            if (ModelState.IsValid)
            {
                var workflow = new Workflow
                {
                    Name = model.Name,
                    Description = model.Description,
                    GraphData = model.GraphData,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };
                await _workflowRepository.AddAsync(workflow);
                await _workflowRepository.SaveChangesAsync();
                return RedirectToAction("Edit", new { id = workflow.Id });
            }
            return View(model);
        }

        // UPDATED: Now fully async
        public async Task<ActionResult> Edit(int id)
        {
            var workflow = await _workflowRepository.GetByIdAsync(id);
            if (workflow == null) return HttpNotFound();

            var model = new WorkflowViewModel
            {
                Id = workflow.Id,
                Name = workflow.Name,
                Description = workflow.Description,
                // GraphData is now loaded via API call, so we don't need to pass it here.
            };
            return View(model);
        }

        // NEW: API endpoint to fetch workflow graph data
        [HttpGet]
        public async Task<JsonResult> GetWorkflowData(int id)
        {
            var workflow = await _workflowRepository.GetByIdAsync(id);
            if (workflow == null)
            {
                Response.StatusCode = 404;
                return Json(null, JsonRequestBehavior.AllowGet);
            }
            return Json(new { GraphData = workflow.GraphData }, JsonRequestBehavior.AllowGet);
        }

        // UPDATED: This action now only saves the graph data from the editor
        [HttpPost]
        public async Task<JsonResult> SaveWorkflowData(int id, string graphData)
        {
            try
            {
                var workflow = await _workflowRepository.GetByIdAsync(id);
                if (workflow != null)
                {
                    workflow.GraphData = graphData;
                    workflow.ModifiedDate = DateTime.Now;
                    _workflowRepository.Update(workflow); // Update can remain sync
                    await _workflowRepository.SaveChangesAsync();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Workflow not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // UPDATED: This action queues a job instead of running FFmpeg
        [HttpPost]
        public async Task<JsonResult> CaptureFrame(string streamUrl, int workflowId)
        {
            if (string.IsNullOrWhiteSpace(streamUrl) || !streamUrl.StartsWith("rtsp://"))
            {
                return Json(new { success = false, message = "Invalid RTSP URL format." });
            }

            try
            {
                var jobId = await _jobService.CreateCaptureJobAsync(streamUrl, workflowId);
                return Json(new { success = true, jobId, message = "Capture job has been queued." });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new { success = false, message = "Failed to queue capture job." });
            }
        }

        // The real execution engine would be built out here.
        [HttpPost]
        public JsonResult ExecuteWorkflow(int id, string graphData)
        {
            // In a real scenario, you'd parse the graphData JSON here,
            // determine the first step, and begin execution.
            // For now, it just returns a success message.
            return Json(new { success = true, message = "Workflow execution started on the server." });
        }
    }
}