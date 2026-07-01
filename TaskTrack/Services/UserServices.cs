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
    public class UserServices : IUserServices
    {
        private readonly IHttpContextAccessor _http;
        private readonly ApplicationDbContext _context;
        public UserServices(IHttpContextAccessor http, ApplicationDbContext context)
        {
            _http = http;
            _context = context;
        }
        public async Task<UserListResponse> GetUserLists(JQueryDataTableModel model, string searchTerm, bool? isActive)
        {
            var userLists = new UserListResponse
            {
                Data = new List<UserModel>()
            };
            List<UserModel> userModels = new List<UserModel>();
            string connectionString = _context.Database.GetDbConnection().ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("USP_GetAllUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@SearchTerm", (object)searchTerm ?? DBNull.Value);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            userModels.Add(new UserModel
                            {
                                UserId = reader["UserId"] != DBNull.Value ? Convert.ToString(reader["UserId"]) : string.Empty,
                                UserName = reader["UserName"] != DBNull.Value ? reader["UserName"].ToString() : string.Empty,
                                UserEmail = reader["UserEmail"] != DBNull.Value ? reader["UserEmail"].ToString() : string.Empty,
                                IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                                UserRole = reader["UserRole"] != DBNull.Value ? reader["UserRole"].ToString() : string.Empty,
                                CreatedDateTime = reader["CreatedDateTime"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDateTime"]) : DateTime.MinValue,
                                ModifiedDateTime = reader["ModifiedDateTime"] != DBNull.Value ? Convert.ToDateTime(reader["ModifiedDateTime"]) : DateTime.MinValue
                            });
                        }
                    }
                }
            }
            
            userLists.Data = userModels.Skip(model.start * model.length).Take(model.length).ToList();
            
            return new UserListResponse
            {
                recordsTotal = userModels.Count,
                Data = userLists.Data
            };
        }
        public async Task<bool> ToggleUserStatus(string userId, bool status)
        {
            try
            {
                string currUserId = _http.HttpContext?.User?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? string.Empty;
                var isSuccessParam = new SqlParameter("@IsSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC USP_ManageUserAccess @UserId, @IsActive, @ModifiedBy, @IsSuccess OUTPUT",
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@IsActive", status),
                    new SqlParameter("@ModifiedBy", currUserId),
                    isSuccessParam);

                return (bool)isSuccessParam.Value;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
