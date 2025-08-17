# 🔐 SecureFileTransfer

A production-ready, enterprise-grade secure file sharing platform built with ASP.NET Core 8.0, featuring military-grade encryption, two-factor authentication, and role-based access control.

## ✨ Features

### 🔒 Security & Encryption
- **AES-256 Encryption** - Military-grade encryption for all files with unique keys per file
- **Two-Factor Authentication (2FA)** - TOTP-based 2FA with QR code generation
- **Role-Based Access Control** - Admin and User roles with granular permissions
- **SSL/TLS Support** - Custom certificate configuration for production deployments
- **Strong Password Policies** - 12+ character requirements with complexity validation
- **Account Lockout Protection** - 15-minute lockout after 5 failed attempts

### 📁 File Management
- **Secure File Upload/Download** - Size validation (50MB limit) and type filtering
- **File Type Validation** - Security filtering to block executable files
- **Access Level Control** - Private, Shared, and Public file access levels
- **File Sharing Capabilities** - Secure sharing between authenticated users
- **Audit Trail** - Complete tracking of uploads, ownership, and access

### 🏗️ Architecture
- **Clean Architecture** - Separation of concerns with service layer pattern
- **Dependency Injection** - Modern .NET dependency management
- **Repository Pattern** - Entity Framework Core with code-first approach
- **Async/Await** - Optimized performance throughout the application
- **Comprehensive Error Handling** - Structured logging and user feedback

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 8.0, C# 12
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Core Identity with custom 2FA
- **Encryption**: AES-256 with secure key management
- **Frontend**: Razor Views with modern CSS
- **Security**: Anti-forgery tokens, input validation, HTTPS enforcement

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (Express or higher)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/SecureFileTransfer.git
   cd SecureFileTransfer
   ```

2. **Configure the database**
   - Update the connection string in `appsettings.json`
   - Run the application to automatically create the database and seed initial data

3. **Build and run**
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```

4. **Access the application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`
   - Default admin credentials: `admin@example.com` / `admin123`
   - Default user credentials: `user@example.com` / `user123`

### Environment Configuration

The application supports environment-specific configuration:
- `appsettings.json` - Base configuration
- `appsettings.Development.json` - Development overrides
- Environment variables for SSL certificates and database connections

## 🔧 Configuration

### Database Connection
Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=SecureFileTransfer;Trusted_Connection=true;"
  }
}
```

### SSL/TLS Configuration
Set environment variables for SSL certificates:
```bash
SSL_CERT_PATH=/path/to/certificate.pem
SSL_KEY_PATH=/path/to/private-key.pem
```

### File Storage
Configure file storage settings in `appsettings.json`:
```json
{
  "FileStorage": {
    "MaxFileSizeMB": 50,
    "AllowedFileTypes": ".jpg,.jpeg,.png,.pdf,.docx,.xlsx,.txt,.zip",
    "UploadPath": "uploads"
  }
}
```

## 📊 Database Schema

The application uses Entity Framework Core with the following key entities:
- **ApplicationUser** - Extended user model with 2FA support
- **FileModel** - File metadata with encryption and access control
- **IdentityRole** - Role-based access control

## 🔐 Security Features

### Encryption Implementation
- AES-256 encryption with unique keys per file
- Secure key storage and management
- IV (Initialization Vector) for each encryption operation

### Authentication & Authorization
- Multi-factor authentication with TOTP
- Role-based access control
- Session management with secure cookies
- CSRF protection with anti-forgery tokens

### File Security
- File type validation and filtering
- Size limits and validation
- Secure file storage with encrypted metadata
- Access control and sharing permissions

## 🧪 Testing

The application includes comprehensive error handling and logging:
- Structured logging throughout the application
- User-friendly error messages
- Detailed logging for debugging and monitoring

## 🚀 Deployment

### Production Considerations
- Use HTTPS with valid SSL certificates
- Configure proper database connection strings
- Set up logging and monitoring
- Implement backup strategies for file storage
- Configure firewall and network security

### Docker Support
The application can be containerized for deployment:
```bash
docker build -t securefiletransfer .
docker run -p 8080:80 securefiletransfer
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with ASP.NET Core 8.0
- Uses Entity Framework Core for data access
- Implements industry-standard security practices
- Designed for enterprise-grade deployments

## 📞 Support

For support and questions:
- Create an issue in the GitHub repository
- Review the documentation and code comments
- Check the application logs for detailed error information

---

**Built with ❤️ using modern .NET technologies for secure, scalable file sharing solutions.**
