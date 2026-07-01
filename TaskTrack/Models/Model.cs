namespace TaskTrack.Models
{
    public class AdminDashboardStatsModel
    {
        public int TotalNoOfTask { get; set; }
        public int PendingTaskCount { get; set; }
        public int CompletedTaskCount { get; set; }
        public int TotalNoOfUsers { get; set; }
    }
}
