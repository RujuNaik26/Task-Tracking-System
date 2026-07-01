using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IUserServices
    {
        public Task<UserListResponse> GetUserLists(JQueryDataTableModel model, string searchTerm, bool? isActive);
        public Task<bool> ToggleUserStatus(string userId, bool status);
    }
}
