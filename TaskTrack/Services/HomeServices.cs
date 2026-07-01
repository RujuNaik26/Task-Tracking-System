using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using TaskTrack.Data;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Services
{
    public class HomeServices:IHomeServices
    {
        private readonly ApplicationDbContext _context;
        public HomeServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<AdminDashboardStatsModel> GetAdminStatsData()
        {
            var adminDashboardStats = new AdminDashboardStatsModel();
            string connectionString = _context.Database.GetDbConnection().ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("USP_AdminDashboardStats", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync()) // Ensure reading data
                        {
                            adminDashboardStats.CompletedTaskCount = reader["CompletedTaskCount"] != DBNull.Value ? Convert.ToInt32(reader["CompletedTaskCount"]) : 0;
                            adminDashboardStats.PendingTaskCount = reader["PendingTaskCount"] != DBNull.Value ? Convert.ToInt32(reader["PendingTaskCount"]) : 0;
                            adminDashboardStats.TotalNoOfTask = reader["TotalNoOfTask"] != DBNull.Value ? Convert.ToInt32(reader["TotalNoOfTask"]) : 0;
                            adminDashboardStats.TotalNoOfUsers = reader["TotalNoOfUsers"] != DBNull.Value ? Convert.ToInt32(reader["TotalNoOfUsers"]) : 0;
                        }
                    }
                }
            }
            return adminDashboardStats;
        }
    }
}
