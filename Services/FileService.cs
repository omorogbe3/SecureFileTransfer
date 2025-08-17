using Microsoft.EntityFrameworkCore;
using SecureFileTransfer.Data;
using SecureFileTransfer.Models;

namespace SecureFileTransfer.Services
{
    public interface IFileService
    {
        Task<FileModel> UploadFileAsync(IFormFile file, string userId, bool encrypt, string accessLevel);
        Task<(byte[] FileData, string FileName, string ContentType)> DownloadFileAsync(int fileId, string userId);
        Task<IEnumerable<FileModel>> GetUserFilesAsync(string userId);
        Task<IEnumerable<FileModel>> GetSharedFilesAsync(string userId);
        Task<bool> DeleteFileAsync(int fileId, string userId);
        Task<bool> ShareFileAsync(int fileId, string userId, string sharedWithUserId);
    }

    public class FileService : IFileService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEncryptionService _encryptionService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileService> _logger;

        public FileService(
            ApplicationDbContext context,
            IEncryptionService encryptionService,
            IWebHostEnvironment environment,
            ILogger<FileService> logger)
        {
            _context = context;
            _encryptionService = encryptionService;
            _environment = environment;
            _logger = logger;
        }

        public async Task<FileModel> UploadFileAsync(IFormFile file, string userId, bool encrypt, string accessLevel)
        {
            try
            {
                // Create storage directory if it doesn't exist
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate a unique filename to prevent overwriting
                string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Read file into memory
                using MemoryStream memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                byte[] fileData = memoryStream.ToArray();

                // Encrypt file if requested
                string? encryptionKey = null;
                string? encryptionIV = null;

                if (encrypt)
                {
                    var (encryptedData, key, iv) = await _encryptionService.EncryptFileAsync(fileData);
                    fileData = encryptedData;
                    encryptionKey = key;
                    encryptionIV = iv;
                }

                // Save file to disk
                await File.WriteAllBytesAsync(filePath, fileData);

                // Create file record in database
                var fileModel = new FileModel
                {
                    FileName = file.FileName,
                    ContentType = file.ContentType,
                    FileSize = file.Length,
                    UploadDate = DateTime.UtcNow,
                    IsEncrypted = encrypt,
                    FilePath = uniqueFileName,
                    EncryptionKey = encryptionKey,
                    EncryptionIV = encryptionIV,
                    AccessLevel = accessLevel,
                    OwnerId = userId
                };

                _context.Files.Add(fileModel);
                await _context.SaveChangesAsync();

                return fileModel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                throw new ApplicationException("File upload failed", ex);
            }
        }

        public async Task<(byte[] FileData, string FileName, string ContentType)> DownloadFileAsync(int fileId, string userId)
        {
            var file = await _context.Files
                .FirstOrDefaultAsync(f => f.Id == fileId);

            if (file == null)
            {
                throw new FileNotFoundException("File not found");
            }

            // Check access permissions
            bool hasAccess = false;

            if (file.OwnerId == userId)
            {
                // User owns the file
                hasAccess = true;
            }
            else if (file.AccessLevel == "Public")
            {
                // File is public
                hasAccess = true;
            }
            else if (file.AccessLevel == "Shared" && !string.IsNullOrEmpty(file.SharedWithUserIds))
            {
                // Check if file is shared with this user
                var sharedWithIds = file.SharedWithUserIds.Split(',');
                hasAccess = sharedWithIds.Contains(userId);
            }

            if (!hasAccess)
            {
                throw new UnauthorizedAccessException("You don't have permission to access this file");
            }

            // Get file path
            string filePath = Path.Combine(_environment.WebRootPath, "uploads", file.FilePath);

            if (!System.IO.File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found on server");
            }

            // Read file
            byte[] fileData = await System.IO.File.ReadAllBytesAsync(filePath);

            // Decrypt if necessary
            if (file.IsEncrypted && !string.IsNullOrEmpty(file.EncryptionKey) && !string.IsNullOrEmpty(file.EncryptionIV))
            {
                fileData = await _encryptionService.DecryptFileAsync(fileData, file.EncryptionKey, file.EncryptionIV);
            }

            return (fileData, file.FileName, file.ContentType);
        }

        public async Task<IEnumerable<FileModel>> GetUserFilesAsync(string userId)
        {
            return await _context.Files
                .Where(f => f.OwnerId == userId)
                .OrderByDescending(f => f.UploadDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FileModel>> GetSharedFilesAsync(string userId)
        {
            // Get files shared with the user
            var sharedFiles = await _context.Files
                .Where(f => f.AccessLevel == "Shared" && f.SharedWithUserIds != null && f.SharedWithUserIds.Contains(userId))
                .ToListAsync();

            // Get public files
            var publicFiles = await _context.Files
                .Where(f => f.AccessLevel == "Public" && f.OwnerId != userId)
                .ToListAsync();

            return sharedFiles.Concat(publicFiles).OrderByDescending(f => f.UploadDate);
        }

        public async Task<bool> DeleteFileAsync(int fileId, string userId)
        {
            var file = await _context.Files
                .FirstOrDefaultAsync(f => f.Id == fileId);

            if (file == null)
            {
                return false;
            }

            // Only the owner can delete the file
            if (file.OwnerId != userId)
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this file");
            }

            // Delete physical file
            string filePath = Path.Combine(_environment.WebRootPath, "uploads", file.FilePath);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            // Remove from database
            _context.Files.Remove(file);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ShareFileAsync(int fileId, string userId, string sharedWithUserId)
        {
            var file = await _context.Files
                .FirstOrDefaultAsync(f => f.Id == fileId);

            if (file == null)
            {
                return false;
            }

            // Only the owner can share the file
            if (file.OwnerId != userId)
            {
                throw new UnauthorizedAccessException("You don't have permission to share this file");
            }

            // Update access level and shared users
            file.AccessLevel = "Shared";

            if (string.IsNullOrEmpty(file.SharedWithUserIds))
            {
                file.SharedWithUserIds = sharedWithUserId;
            }
            else
            {
                var sharedWithIds = file.SharedWithUserIds.Split(',').ToList();
                if (!sharedWithIds.Contains(sharedWithUserId))
                {
                    sharedWithIds.Add(sharedWithUserId);
                    file.SharedWithUserIds = string.Join(",", sharedWithIds);
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}