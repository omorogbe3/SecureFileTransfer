using System.ComponentModel.DataAnnotations;

namespace SecureFileTransfer.ViewModels
{
    public class UploadFileViewModel
    {
        [Required(ErrorMessage = "Please select a file to upload")]
        [Display(Name = "File")]
        public IFormFile? File { get; set; }

        [Display(Name = "Encrypt file")]
        public bool Encrypt { get; set; } = true;

        [Required]
        [Display(Name = "Access Level")]
        public string AccessLevel { get; set; } = "Private";
    }

    public class ShareFileViewModel
    {
        public int FileId { get; set; }

        public string FileName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email of user to share with")]
        public string Email { get; set; } = string.Empty;
    }
}