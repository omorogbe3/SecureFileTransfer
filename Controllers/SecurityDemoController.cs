using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SecureFileTransfer.ViewModels;
using System.Data;
using System.Text.Encodings.Web;

namespace SecureFileTransfer.Controllers
{
    public class SecurityDemoController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly HtmlEncoder _htmlEncoder;
        private readonly ILogger<SecurityDemoController> _logger;

        public SecurityDemoController(
            IConfiguration configuration,
            HtmlEncoder htmlEncoder,
            ILogger<SecurityDemoController> logger)
        {
            _configuration = configuration;
            _htmlEncoder = htmlEncoder;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        #region SQL Injection Demo

        [HttpGet]
        public IActionResult SqlInjection()
        {
            var model = new SqlInjectionViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SecureSqlSearch(SqlInjectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("SqlInjection", model);
            }

            try
            {
                // Secure implementation using parameterized query
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Parameterized query
                    string query = "SELECT Id, Username, Email FROM Users WHERE Username = @Username";
                    using (var command = new SqlCommand(query, connection))
                    {
                        // Add parameter
                        command.Parameters.AddWithValue("@Username", model.Username);

                        // Execute query
                        using (var reader = command.ExecuteReader())
                        {
                            var results = new List<UserViewModel>();
                            while (reader.Read())
                            {
                                results.Add(new UserViewModel
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.GetString(2)
                                });
                            }

                            model.SecureResults = results;
                            model.SecureQuery = query;
                            model.SecureParameters = $"@Username = {model.Username}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in secure SQL search");
                model.SecureError = "Database error occurred.";
            }

            return View("SqlInjection", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VulnerableSqlSearch(SqlInjectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("SqlInjection", model);
            }

            try
            {
                // VULNERABLE implementation using string concatenation
                // WARNING: This is intentionally vulnerable for educational purposes
                // NEVER use this approach in a real application!

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Vulnerable query using string concatenation
                    string query = $"SELECT Id, Username, Email FROM Users WHERE Username = '{model.Username}'";
                    model.VulnerableQuery = query;

                    using (var command = new SqlCommand(query, connection))
                    {
                        // Execute query
                        using (var reader = command.ExecuteReader())
                        {
                            var results = new List<UserViewModel>();
                            while (reader.Read())
                            {
                                results.Add(new UserViewModel
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.GetString(2)
                                });
                            }

                            model.VulnerableResults = results;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in vulnerable SQL search");
                model.VulnerableError = $"SQL Error: {ex.Message}";
            }

            return View("SqlInjection", model);
        }

        [HttpGet]
        public IActionResult UnionSqlInjection()
        {
            var model = new UnionSqlInjectionViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SecureUnionSearch(UnionSqlInjectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("UnionSqlInjection", model);
            }

            try
            {
                // Secure implementation using parameterized query
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Parameterized query
                    string query = "SELECT Id, ProductName, Price FROM Products WHERE CategoryId = @CategoryId";
                    using (var command = new SqlCommand(query, connection))
                    {
                        // Add parameter
                        command.Parameters.AddWithValue("@CategoryId", model.CategoryId);

                        // Execute query
                        using (var reader = command.ExecuteReader())
                        {
                            var results = new List<ProductViewModel>();
                            while (reader.Read())
                            {
                                results.Add(new ProductViewModel
                                {
                                    Id = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Price = reader.GetDecimal(2)
                                });
                            }

                            model.SecureResults = results;
                            model.SecureQuery = query;
                            model.SecureParameters = $"@CategoryId = {model.CategoryId}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in secure UNION SQL search");
                model.SecureError = "Database error occurred.";
            }

            return View("UnionSqlInjection", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VulnerableUnionSearch(UnionSqlInjectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("UnionSqlInjection", model);
            }

            try
            {
                // VULNERABLE implementation using string concatenation
                // WARNING: This is intentionally vulnerable for educational purposes
                // NEVER use this approach in a real application!

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Vulnerable query using string concatenation
                    string query = $"SELECT Id, ProductName, Price FROM Products WHERE CategoryId = {model.CategoryId}";
                    model.VulnerableQuery = query;

                    using (var command = new SqlCommand(query, connection))
                    {
                        // Execute query
                        using (var reader = command.ExecuteReader())
                        {
                            var results = new List<ProductViewModel>();
                            while (reader.Read())
                            {
                                results.Add(new ProductViewModel
                                {
                                    Id = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Price = reader.GetDecimal(2)
                                });
                            }

                            model.VulnerableResults = results;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in vulnerable UNION SQL search");
                model.VulnerableError = $"SQL Error: {ex.Message}";
            }

            return View("UnionSqlInjection", model);
        }

        #endregion

        #region XSS Demo

        [HttpGet]
        public IActionResult XssDemo()
        {
            var model = new XssDemoViewModel
            {
                SecureComments = new List<string>
                {
                    "Great application! Very secure.",
                    "I love the file transfer feature."
                },
                VulnerableComments = new List<string>
                {
                    "Great application! Very secure.",
                    "I love the file transfer feature."
                }
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSecureComment(XssDemoViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.NewComment))
            {
                ModelState.AddModelError("NewComment", "Comment cannot be empty");
                return View("XssDemo", model);
            }

            // Secure implementation - HTML encoding
            string encodedComment = _htmlEncoder.Encode(model.NewComment);

            if (model.SecureComments == null)
            {
                model.SecureComments = new List<string>();
            }

            model.SecureComments.Add(encodedComment);
            model.NewComment = string.Empty;

            return View("XssDemo", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddVulnerableComment(XssDemoViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.NewComment))
            {
                ModelState.AddModelError("NewComment", "Comment cannot be empty");
                return View("XssDemo", model);
            }

            // VULNERABLE implementation - no encoding
            // WARNING: This is intentionally vulnerable for educational purposes
            // NEVER use this approach in a real application!

            if (model.VulnerableComments == null)
            {
                model.VulnerableComments = new List<string>();
            }

            model.VulnerableComments.Add(model.NewComment);
            model.NewComment = string.Empty;

            return View("XssDemo", model);
        }

        #endregion
    }
}