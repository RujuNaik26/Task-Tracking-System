using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IHomeServices
    {
        public Task<AdminDashboardStatsModel> GetAdminStatsData();
    }
}
