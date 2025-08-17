using System.ComponentModel.DataAnnotations;

namespace SecureFileTransfer.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class ProductViewModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class SqlInjectionViewModel
    {
        [Required]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        // Secure implementation properties
        public string? SecureQuery { get; set; }
        public string? SecureParameters { get; set; }
        public List<UserViewModel>? SecureResults { get; set; }
        public string? SecureError { get; set; }

        // Vulnerable implementation properties
        public string? VulnerableQuery { get; set; }
        public List<UserViewModel>? VulnerableResults { get; set; }
        public string? VulnerableError { get; set; }
    }

    public class UnionSqlInjectionViewModel
    {
        [Required]
        [Display(Name = "Category ID")]
        public int CategoryId { get; set; }

        // Secure implementation properties
        public string? SecureQuery { get; set; }
        public string? SecureParameters { get; set; }
        public List<ProductViewModel>? SecureResults { get; set; }
        public string? SecureError { get; set; }

        // Vulnerable implementation properties
        public string? VulnerableQuery { get; set; }
        public List<ProductViewModel>? VulnerableResults { get; set; }
        public string? VulnerableError { get; set; }
    }

    public class XssDemoViewModel
    {
        [Display(Name = "New Comment")]
        public string NewComment { get; set; } = string.Empty;

        public List<string>? SecureComments { get; set; }
        public List<string>? VulnerableComments { get; set; }
    }
}