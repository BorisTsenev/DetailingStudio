using DetailingStudio.Services.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace DetailingStudio.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService dashboardService;


        public DashboardController(IDashboardService dashboardService)
        {
            this.dashboardService = dashboardService;
        }



        public async Task<IActionResult> Index()
        {
            var model = await dashboardService.GetDashboardAsync();

            return View(model);
        }
    }
}