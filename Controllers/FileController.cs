using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureFileTransfer.Models;
using SecureFileTransfer.Services;
using SecureFileTransfer.ViewModels;
using System.Linq;

namespace SecureFileTransfer.Controllers
{
    [Authorize]
    public class FileController : Controller
    {
        private readonly IFileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<FileController> _logger;

        public FileController(
            IFileService fileService,
            UserManager<ApplicationUser> userManager,
            ILogger<FileController> logger)
        {
            _fileService = fileService;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(UploadFileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var userId = _userManager.GetUserId(User);

                if (model.File != null && model.File.Length > 0)
                {
                    // Validate file size
                    if (model.File.Length > 50 * 1024 * 1024) // 50MB limit
                    {
                        ModelState.AddModelError("File", "File size exceeds the 50MB limit");
                        return View(model);
                    }

                    // Validate file extension for security
                    var extension = Path.GetExtension(model.File.FileName).ToLowerInvariant();
                    var dangerousExtensions = new[] { ".exe", ".bat", ".cmd", ".sh", ".php", ".js" };

                    if (dangerousExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("File", $"Files with {extension} extension are not allowed for security reasons");
                        return View(model);
                    }

                    // Upload file
                    var fileModel = await _fileService.UploadFileAsync(
                        model.File,
                        userId,
                        model.Encrypt,
                        model.AccessLevel);

                    TempData["SuccessMessage"] = $"File '{model.File.FileName}' uploaded successfully{(model.Encrypt ? " and encrypted" : "")}!";
                    return RedirectToAction(nameof(MyFiles));
                }
                else
                {
                    ModelState.AddModelError("File", "Please select a file to upload");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                ModelState.AddModelError(string.Empty, "An error occurred while uploading the file. Please try again.");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> MyFiles()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var files = await _fileService.GetUserFilesAsync(userId);

                return View(files);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user files");
                TempData["ErrorMessage"] = "An error occurred while retrieving your files.";
                return View(Enumerable.Empty<FileModel>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> SharedFiles()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var files = await _fileService.GetSharedFilesAsync(userId);

                return View(files);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving shared files");
                TempData["ErrorMessage"] = "An error occurred while retrieving shared files.";
                return View(Enumerable.Empty<FileModel>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var (fileData, fileName, contentType) = await _fileService.DownloadFileAsync(id, userId);

                return File(fileData, contentType, fileName);
            }
            catch (UnauthorizedAccessException)
            {
                TempData["ErrorMessage"] = "You don't have permission to download this file.";
                return RedirectToAction(nameof(MyFiles));
            }
            catch (FileNotFoundException)
            {
                TempData["ErrorMessage"] = "The requested file was not found.";
                return RedirectToAction(nameof(MyFiles));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file");
                TempData["ErrorMessage"] = "An error occurred while downloading the file.";
                return RedirectToAction(nameof(MyFiles));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var result = await _fileService.DeleteFileAsync(id, userId);

                if (result)
                {
                    TempData["SuccessMessage"] = "File deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "The file could not be deleted.";
                }
            }
            catch (UnauthorizedAccessException)
            {
                TempData["ErrorMessage"] = "You don't have permission to delete this file.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file");
                TempData["ErrorMessage"] = "An error occurred while deleting the file.";
            }

            return RedirectToAction(nameof(MyFiles));
        }

        [HttpGet]
        public async Task<IActionResult> Share(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var files = await _fileService.GetUserFilesAsync(userId);
                var file = files.FirstOrDefault(f => f.Id == id);

                if (file == null)
                {
                    TempData["ErrorMessage"] = "File not found.";
                    return RedirectToAction(nameof(MyFiles));
                }

                var model = new ShareFileViewModel
                {
                    FileId = file.Id,
                    FileName = file.FileName
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error preparing file sharing");
                TempData["ErrorMessage"] = "An error occurred while preparing to share the file.";
                return RedirectToAction(nameof(MyFiles));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Share(ShareFileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var userId = _userManager.GetUserId(User);

                // Find user by email
                var userToShareWith = await _userManager.FindByEmailAsync(model.Email);

                if (userToShareWith == null)
                {
                    ModelState.AddModelError("Email", "User not found.");
                    return View(model);
                }

                var result = await _fileService.ShareFileAsync(model.FileId, userId, userToShareWith.Id);

                if (result)
                {
                    TempData["SuccessMessage"] = $"File shared successfully with {model.Email}.";
                    return RedirectToAction(nameof(MyFiles));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Failed to share the file.");
                }
            }
            catch (UnauthorizedAccessException)
            {
                ModelState.AddModelError(string.Empty, "You don't have permission to share this file.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sharing file");
                ModelState.AddModelError(string.Empty, "An error occurred while sharing the file.");
            }

            return View(model);
        }
    }
}