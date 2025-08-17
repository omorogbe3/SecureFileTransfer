namespace SecureFileTransfer.Models
{
    public class FileModel
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; }
        public bool IsEncrypted { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string? EncryptionKey { get; set; }
        public string? EncryptionIV { get; set; }

        // Access control
        public string AccessLevel { get; set; } = "Private"; // Private, Shared, Public

        // Relationship with ApplicationUser
        public string OwnerId { get; set; } = string.Empty;
        public virtual ApplicationUser? Owner { get; set; }

        // For shared files
        public string? SharedWithUserIds { get; set; }
    }
}