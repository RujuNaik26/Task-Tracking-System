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
    public class UserController : Controller
    {
        private readonly IUserServices _userservice;
        public UserController(IUserServices userservice)
        {
            _userservice = userservice;
        }
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> GetUserLists()
        {
            var plength = HttpContext.Request.Form["length"];
            var pstart = HttpContext.Request.Form["start"];
            var pordercolumn = HttpContext.Request.Form["columns[" + HttpContext.Request.Form["order[0][column]"] + "][name]"];
            var psortorder = HttpContext.Request.Form["order[0][dir]"];
            var psearch = HttpContext.Request.Form["search[value]"];

            var status = "";
            int skiptoken;
            skiptoken = Convert.ToInt32(HttpContext.Request.Form["skiptoken"].FirstOrDefault() ?? "0");

            if (HttpContext.Request.Form.ContainsKey("status") && !string.IsNullOrEmpty(HttpContext.Request.Form["status"]))
            {
                status = Convert.ToString(HttpContext.Request.Form["status"]);
            }
            else
            {
                status = "";
            }

            bool? isActive = null;
            if (!string.IsNullOrEmpty(status))
            {
                if (status.ToLower() == "true")
                {
                    isActive = true;
                }
                else
                {
                    isActive = false;
                }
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
            var response = await _userservice.GetUserLists(jQueryDataTableModel, psearch, isActive);

            return Json(new
            {
                recordsFiltered = response.recordsTotal,
                recordsTotal = response.recordsTotal,
                data = response.Data
            });
        }
        
        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(string userId,bool status)
        {
            try
            {
                bool result = false;
                result = await _userservice.ToggleUserStatus(userId,status);
                if (result == true)
                {
                    return Json(new { success = true, message = "User Status Updated Successfully!" });
                }

                return Json(new { success = false, message = "Cannot Update User Status!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while update the user." });
            }
        }
    }
}
