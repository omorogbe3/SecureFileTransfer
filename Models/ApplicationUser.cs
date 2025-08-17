using Microsoft.AspNetCore.Identity;
using System.IO;

namespace SecureFileTransfer.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Extended properties for the user
        public bool IsTwoFactorEnabled { get; set; }
        public DateTime LastPasswordChangeDate { get; set; }
        public string? ProfilePicture { get; set; }

        // Navigation property for user's files
        public virtual ICollection<FileModel> Files { get; set; } = new List<FileModel>();
    }
}