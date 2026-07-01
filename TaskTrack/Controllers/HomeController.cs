using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHomeServices _homeservice;
        public HomeController(ILogger<HomeController> logger,IHomeServices homeServices, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _homeservice = homeServices;
        }
        public async Task<IActionResult> Index()
        {
            var user =  await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Contains("Admin"))
            {
                return RedirectToAction("Index", "Task");
            }
            return View();
        }

        [HttpPost]
        public IActionResult GetAdminStatsData()
        {
            var data = _homeservice.GetAdminStatsData();
            return Json(new
            {
                IsSuccess = true, Data = data
            });
        }
    }
}
