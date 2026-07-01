using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface ITaskServices
    {
        public Task<TaskListResponse> GetTaskListFilter(JQueryDataTableModel model, string taskName, string taskDescription, string status);
        public Task<TaskViewModel> GetTaskById(int TaskId);
        public Task<bool> DeleteTask(int taskId);
        public Task<bool> InsertUpdateTask(TaskViewModel model);
    }
}
