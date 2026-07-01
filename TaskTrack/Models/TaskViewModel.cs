using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TaskTrack.Models
{
    public class TaskViewModel
    {
        [Key]
        [JsonPropertyName("TaskId")]
        public int TaskId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Task Title")]
        [JsonPropertyName("TaskTitle")]
        public string? TaskTitle { get; set; }

        [StringLength(1000)]
        [JsonPropertyName("Description")]
        public string? Description { get; set; }

        [StringLength(50)]
        [JsonPropertyName("Priority")]
        public string? Priority { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        [JsonPropertyName("DueDate")]
        public DateTime? DueDate { get; set; }

        [StringLength(50)]
        [JsonPropertyName("Status")]
        public string? Status { get; set; }

        [StringLength(500)]
        [Display(Name = "Attachment Path")]
        [JsonPropertyName("AttachmentPath")]
        public string? AttachmentPath { get; set; }

        [Required]
        [Display(Name = "Assigned User")]
        public int? UserId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
        public UserModel User { get; set; }
    }
    public class JQueryDataTableModel
    {
        public int length { get; set; }
        public string ordercolumn { get; set; }
        public string sortorder { get; set; }
        public string search { get; set; }
        public int start { get; set; }
        public int skiptoken { get; set; }
    }
    public class TaskListResponse
    {
        public int recordsFiltered { get; set; }
        public int recordsTotal { get; set; }
        public List<TaskViewModel> Data { get; set; }
    }
}   
