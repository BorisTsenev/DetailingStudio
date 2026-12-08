using DetailingStudio.Models.ViewModels;

namespace DetailingStudio.Services.Core.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardAsync();
    }
}
