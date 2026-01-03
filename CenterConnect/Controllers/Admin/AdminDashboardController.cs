using CenterConnect.Data.Repositories.Interfaces;
//using CenterConnect.Services.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CenterConnect.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    //[Area("Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminDashboardController(IAdminService adminService)
        {
            _adminService = adminService;
        }
       

        public async Task<IActionResult> Index()
        {
            //throw new Exception("Test exception for error handling.");
            var dashboardData = await _adminService.GetDashboardDataAsync();
            return View(dashboardData);
        }
    }
}