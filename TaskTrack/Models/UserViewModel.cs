using System.ComponentModel.DataAnnotations;

namespace TaskTrack.Models
{
    public class UserViewModel
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        [StringLength(100)]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string UserEmail { get; set; }
        [Required]
        [StringLength(200)]
        public string UserPassword { get; set; }
        [Required]
        [StringLength(50)]
        public string UserRole { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedDateTime { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDateTime { get; set; }
        public ICollection<TaskModel> Tasks { get; set; }
    }
    public class UserListResponse
    {
        public int recordsFiltered { get; set; }
        public int recordsTotal { get; set; }
        public List<UserModel> Data { get; set; }
    }
}
