using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTrack.Models
{
    public class TaskModel
    {
        [Key]
        public int TaskId { get; set; }
        [Required]
        [StringLength(200)]
        public string TaskTitle { get; set; }
        [StringLength(1000)]
        public string? Description { get; set; }
        [StringLength(50)]
        public string? Priority { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        [StringLength(50)]
        public string? Status { get; set; }
        [StringLength(500)]
        public string AttachmentPath { get; set; }
        public bool IsDeleted { get; set; } = false;
        [StringLength(500)]
        public string UserId { get; set; }
        [StringLength(500)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDateTime { get; set; }
        [StringLength(500)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
