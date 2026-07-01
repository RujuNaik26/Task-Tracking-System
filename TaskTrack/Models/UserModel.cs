using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TaskTrack.Models
{
    public class UserModel
    {
        [Key]
        [JsonPropertyName("UserId")]
        public string UserId { get; set; }
        [Required]
        [StringLength(100)]
        [JsonPropertyName("UserName")]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(200)]
        [JsonPropertyName("UserEmail")]
        public string UserEmail { get; set; }
        [Required]
        [StringLength(200)]
        public string UserPassword { get; set; }
        [Required]
        [StringLength(50)]
        [JsonPropertyName("UserRole")]
        public string UserRole { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        [JsonPropertyName("CreatedDateTime")]
        public DateTime CreatedDateTime { get; set; }
        public int? ModifiedBy { get; set; }
        [JsonPropertyName("ModifiedDateTime")]
        public DateTime? ModifiedDateTime { get; set; }
        public ICollection<TaskModel> Tasks { get; set; }
    }
}
