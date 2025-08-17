using Microsoft.AspNetCore.Identity;
using SecureFileTransfer.Models;

namespace SecureFileTransfer.Services
{
    public interface ITwoFactorService
    {
        Task<string> GenerateQrCodeUriAsync(ApplicationUser user, string authenticatorKey);
        Task<string> GenerateAuthenticatorKeyAsync(ApplicationUser user);
        Task<bool> VerifyTwoFactorTokenAsync(ApplicationUser user, string token);
    }

    public class TwoFactorService : ITwoFactorService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<TwoFactorService> _logger;

        public TwoFactorService(
            UserManager<ApplicationUser> userManager,
            ILogger<TwoFactorService> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<string> GenerateQrCodeUriAsync(ApplicationUser user, string authenticatorKey)
        {
            // Format the authenticator app URI
            string appName = "SecureFileTransfer";
            string qrCodeUri = $"otpauth://totp/{Uri.EscapeDataString(appName)}:{Uri.EscapeDataString(user.Email)}?secret={authenticatorKey}&issuer={Uri.EscapeDataString(appName)}&digits=6";

            return qrCodeUri;
        }

        public async Task<string> GenerateAuthenticatorKeyAsync(ApplicationUser user)
        {
            try
            {
                // Reset the authenticator key
                await _userManager.ResetAuthenticatorKeyAsync(user);

                // Get the new key
                string authenticatorKey = await _userManager.GetAuthenticatorKeyAsync(user);

                return authenticatorKey;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating authenticator key");
                throw new ApplicationException("Failed to generate authenticator key", ex);
            }
        }

        public async Task<bool> VerifyTwoFactorTokenAsync(ApplicationUser user, string token)
        {
            try
            {
                bool isValid = await _userManager.VerifyTwoFactorTokenAsync(
                    user, _userManager.Options.Tokens.AuthenticatorTokenProvider, token);

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying two-factor token");
                return false;
            }
        }
    }
}