using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using TaskTrack.Data;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Controllers
{
    [Authorize]
    public class TaskController : Controller
    {
        private readonly ITaskServices _taskservice;
        public TaskController(ITaskServices taskservice)
        {
            _taskservice = taskservice;
        }
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> GetTaskLists()
        {
            var plength = HttpContext.Request.Form["length"];
            var pstart = HttpContext.Request.Form["start"];
            var pordercolumn = HttpContext.Request.Form["columns[" + HttpContext.Request.Form["order[0][column]"] + "][name]"];
            var psortorder = HttpContext.Request.Form["order[0][dir]"];
            var psearch = HttpContext.Request.Form["search[value]"];

            var taskName = "";
            var taskDescription = "";
            var status = "";
            //var AllClients = "";
            int skiptoken;
            skiptoken = Convert.ToInt32(HttpContext.Request.Form["skiptoken"].FirstOrDefault() ?? "0");
            if (HttpContext.Request.Form.ContainsKey("taskName") && !string.IsNullOrEmpty(HttpContext.Request.Form["taskName"]))
            {
                taskName = Convert.ToString(HttpContext.Request.Form["taskName"]);
            }
            else
            {
                taskName = "";
            }
            if (HttpContext.Request.Form.ContainsKey("taskDescription") && !string.IsNullOrEmpty(HttpContext.Request.Form["taskDescription"]))
            {
                taskDescription = HttpContext.Request.Form["taskDescription"];
            }
            else
            {
                taskDescription = null;
            }

            if (HttpContext.Request.Form.ContainsKey("status") && !string.IsNullOrEmpty(HttpContext.Request.Form["status"]))
            {
                status = Convert.ToString(HttpContext.Request.Form["status"]);
            }
            else
            {
                status = "";
            }

            int pageSize = !string.IsNullOrEmpty(plength) ? Convert.ToInt32(plength) : 0;
            int pageNumber = !string.IsNullOrEmpty(pstart) ? Convert.ToInt32(pstart) / pageSize : 0;

            JQueryDataTableModel jQueryDataTableModel = new JQueryDataTableModel
            {
                length = pageSize,
                start = pageNumber,
                ordercolumn = pordercolumn,
                sortorder = psortorder,
                search = psearch,
                skiptoken = skiptoken
            };
            var response = await _taskservice.GetTaskListFilter(jQueryDataTableModel, taskName, taskDescription, status);

            return Json(new
            {
                recordsFiltered = response.recordsTotal,
                data = response.Data
            });

        }

        [HttpGet]
        public async Task<IActionResult> AddTask()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> InsertTask(TaskViewModel model,IFormFile file)
        {
            if (file != null)
            {
                var allowedTypes = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedTypes.Contains(extension))
                {
                    ModelState.AddModelError("file", "Only JPG, PNG, and PDF files are allowed.");
                }

                if (file.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("file", "File size must not exceed 2 MB.");
                }

                string savePath = await AttachmentUploadInLocal(file);
                model.AttachmentPath = savePath;
            }

            bool result = await _taskservice.InsertUpdateTask(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Task Inserted Successfully!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong!";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditTask(int TaskId)
        {
            var viewModel = await _taskservice.GetTaskById(TaskId);
            if(viewModel != null)
            {
                return View(viewModel);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTask(TaskViewModel model, IFormFile file)
        {
            bool result = false;
            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName).ToLower();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("file", "Only .jpg, .jpeg, .png, and .pdf files are allowed.");
                    return View("EditTask", model);
                }

                if (file.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("file", "File size should not exceed 2 MB.");
                    return View("EditTask", model);
                }

                string SavePath = await AttachmentUploadInLocal(file);
                model.AttachmentPath = SavePath;
            }

            result = await _taskservice.InsertUpdateTask(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Task Updated Successfully!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Something Went Wrong!";
                return RedirectToAction("Index");
            }
        }

        private async Task<string> AttachmentUploadInLocal(IFormFile fileAttachment)
        {
            try
            {
                string newFileName = Path.GetFileName(fileAttachment.FileName);
                string folderName = "Attachments";
                string wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);

                if (!Directory.Exists(wwwRootPath))
                {
                    Directory.CreateDirectory(wwwRootPath);
                }

                string fullSavePath = Path.Combine(wwwRootPath, newFileName);

                using (var stream = new FileStream(fullSavePath, FileMode.Create))
                {
                    await fileAttachment.CopyToAsync(stream);
                }

                // ✅ Return relative URL path for frontend use
                return "/" + folderName + "/" + newFileName;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTaskByID(int Id)
        {
            try
            {
                var viewModel = await _taskservice.GetTaskById(Id);
                if (viewModel != null)
                {
                    return PartialView("_deleteTask", viewModel);
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching the task by Id." });
            }
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteTask(int id)
        {
            try
            {
                bool result = false;
                result = await _taskservice.DeleteTask(id);
                if (result == true)
                {
                    return Json(new { success = true, message = "Task Deleted Successfully!" });
                }

                return Json(new { success = false, message = "Cannot Delete Task!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while deleting the task." });
            }
        }
    }
}
