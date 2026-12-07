using DetailingStudio.Services.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace DetailingStudio.Areas.Administration.Controllers
{
    
    public class DashboardController : AdminBaseController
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