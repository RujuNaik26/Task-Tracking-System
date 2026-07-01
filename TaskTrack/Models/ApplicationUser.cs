using Microsoft.AspNetCore.Identity;

namespace TaskTrack.Models
{
    public class ApplicationUser : IdentityUser
    {
        //public string? UserName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDateTime { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
