using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using TaskTrack.Interfaces;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.WebRequestMethods;
using TaskTrack.Models;
using TaskTrack.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TaskTrack.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly IHttpContextAccessor _http;
        private readonly ApplicationDbContext _context;
        public TaskServices(IHttpContextAccessor http,ApplicationDbContext context)
        {
            _http = http;
            _context = context;
        }
        public async Task<TaskListResponse> GetTaskListFilter(JQueryDataTableModel model, string taskName, string taskDescription, string status)
        {
            List<TaskViewModel> taskList = new List<TaskViewModel>();
            try
            {
                int skip = model.start * model.length;
                int take = model.length;

                string currUserId = _http.HttpContext?.User?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? string.Empty;
                string currUserRole = _http.HttpContext?.User?.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value ?? string.Empty;

                List<TaskViewModel> taskViewModels = new List<TaskViewModel>();

                string connectionString = _context.Database.GetDbConnection().ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("USP_GetAllTasks", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", currUserId);
                        cmd.Parameters.AddWithValue("@UserRole", (object)currUserRole ?? DBNull.Value);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                taskViewModels.Add(new TaskViewModel
                                {
                                    TaskId = reader["TaskId"] != DBNull.Value ? Convert.ToInt32(reader["TaskId"]) : 0,
                                    TaskTitle = reader["TaskTitle"] != DBNull.Value ? reader["TaskTitle"].ToString() : string.Empty,
                                    DueDate = reader["DueDate"] != DBNull.Value ? Convert.ToDateTime(reader["DueDate"]) : DateTime.MinValue,
                                    Description = reader["Description"] != DBNull.Value ? Convert.ToString(reader["Description"]) : string.Empty,
                                    Priority = reader["Priority"] != DBNull.Value ? reader["Priority"].ToString() : string.Empty,
                                    Status = reader["Status"] != DBNull.Value ? Convert.ToString(reader["Status"]) : string.Empty,
                                    AttachmentPath = reader["AttachmentPath"] != DBNull.Value ? Convert.ToString(reader["AttachmentPath"]) : string.Empty
                                });
                            }
                        }
                    }
                }

                taskViewModels = taskViewModels.Skip(skip).Take(take).ToList();

                return new TaskListResponse
                {
                    recordsTotal = taskViewModels.Count,
                    Data = taskViewModels
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<TaskViewModel> GetTaskById(int TaskId)
        {
            TaskViewModel taskList = null;
            try
            {
                string currUserId = _http.HttpContext?.User?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? string.Empty;
                string currUserRole = _http.HttpContext?.User?.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value ?? string.Empty;

                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    var rawResult = await _context.TaskTable
                        .FromSqlInterpolated($@"EXEC USP_GetAllTasks {currUserId}, {currUserRole},{TaskId}")
                        .ToListAsync();

                    await transaction.CommitAsync();

                    taskList = rawResult.Select(x => new TaskViewModel
                    {
                        TaskId = x.TaskId,
                        TaskTitle = x.TaskTitle,
                        DueDate = x.DueDate,
                        Description = x.Description,
                        Priority = x.Priority,
                        Status = x.Status,
                        AttachmentPath = x.AttachmentPath
                    }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return taskList;
        }
        public async Task<bool> DeleteTask(int taskId)
        {
            try
            {
                var isSuccessParam = new SqlParameter("@IsSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };

                await _context.Database.ExecuteSqlRawAsync("EXEC USP_DeleteTask @TaskId, @IsSuccess OUTPUT",
                    new SqlParameter("@TaskId", taskId),
                    isSuccessParam);

                return (bool)isSuccessParam.Value;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<bool> InsertUpdateTask(TaskViewModel model)
        {
            string currUserId = _http.HttpContext?.User?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? string.Empty;
            string currUserRole = _http.HttpContext?.User?.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value ?? string.Empty;

            var isSuccessParam = new SqlParameter("@IsSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC USP_InsertUpdateTasks @UserId, @UserRole, @TaskId, @TaskTitle, @Description, @Priority, @DueDate, @Status, @AttachmentPath, @IsSuccess OUTPUT",
                new SqlParameter("@UserId", currUserId),
                new SqlParameter("@UserRole", currUserRole),
                new SqlParameter("@TaskId", model.TaskId),
                new SqlParameter("@TaskTitle", model.TaskTitle),
                new SqlParameter("@Description", model.Description),
                new SqlParameter("@Priority", model.Priority),
                new SqlParameter("@DueDate", model.DueDate),
                new SqlParameter("@Status", model.Status),
                new SqlParameter("@AttachmentPath", model.AttachmentPath),
                isSuccessParam
            );

            return (bool)isSuccessParam.Value;
        }
    }
}
