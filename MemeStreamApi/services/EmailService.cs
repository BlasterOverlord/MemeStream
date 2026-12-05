using System.Text.Json;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MemeStreamApi.services
{
    public class EmailService : IEmailService
    {
        private const string GoogleTokenEndpoint = "https://oauth2.googleapis.com/token";
        private readonly HttpClient _httpClient;
        private readonly ILogger<EmailService> _logger;

        public EmailService(HttpClient httpClient, ILogger<EmailService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            var smtpServer = GetEnv("SMTP_SERVER", "smtp.gmail.com");
            var portRaw = GetEnv("SMTP_PORT", "587");
            if (!int.TryParse(portRaw, out var smtpPort))
            {
                smtpPort = 587;
            }

            var smtpUsername = GetEnv("SMTP_USERNAME");
            var senderEmail = GetEnv("SENDER_EMAIL", smtpUsername);
            var senderName = GetEnv("SENDER_NAME", "MemeStream");

            if (string.IsNullOrWhiteSpace(smtpUsername) || string.IsNullOrWhiteSpace(senderEmail))
            {
                throw new InvalidOperationException("SMTP_USERNAME and SENDER_EMAIL must be configured in .env.");
            }

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(senderName, senderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            var builder = new BodyBuilder();
            if (isHtml)
            {
                builder.HtmlBody = body;
            }
            else
            {
                builder.TextBody = body;
            }
            email.Body = builder.ToMessageBody();

            var socketOptions = smtpPort == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(smtpServer, smtpPort, socketOptions);

            var clientId = GetEnv("GMAIL_OAUTH_CLIENT_ID");
            var clientSecret = GetEnv("GMAIL_OAUTH_CLIENT_SECRET");
            var refreshToken = GetEnv("GMAIL_OAUTH_REFRESH_TOKEN");
            var smtpPassword = GetEnv("SMTP_PASSWORD");

            if (!string.IsNullOrWhiteSpace(clientId)
                && !string.IsNullOrWhiteSpace(clientSecret)
                && !string.IsNullOrWhiteSpace(refreshToken))
            {
                var accessToken = await GetGoogleAccessTokenAsync(clientId, clientSecret, refreshToken);
                var oauth2 = new SaslMechanismOAuth2(smtpUsername, accessToken);
                await smtp.AuthenticateAsync(oauth2);
            }
            else if (!string.IsNullOrWhiteSpace(smtpPassword))
            {
                await smtp.AuthenticateAsync(smtpUsername, smtpPassword);
            }
            else
            {
                throw new InvalidOperationException(
                    "Email authentication is not configured. Set GMAIL_OAUTH_CLIENT_ID, GMAIL_OAUTH_CLIENT_SECRET, and GMAIL_OAUTH_REFRESH_TOKEN (or SMTP_PASSWORD)."
                );
            }

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }

        private async Task<string> GetGoogleAccessTokenAsync(string clientId, string clientSecret, string refreshToken)
        {
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["refresh_token"] = refreshToken,
                ["grant_type"] = "refresh_token",
            });

            using var response = await _httpClient.PostAsync(GoogleTokenEndpoint, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to refresh Google OAuth2 access token ({StatusCode}): {Body}", response.StatusCode, responseBody);
                throw new InvalidOperationException($"Failed to refresh Gmail OAuth2 access token: {response.StatusCode}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("access_token", out var tokenElement))
            {
                var accessToken = tokenElement.GetString();
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    return accessToken;
                }
            }

            throw new InvalidOperationException("Google OAuth2 token response did not contain an access_token.");
        }

        private static string GetEnv(string key, string fallback = "")
        {
            var value = Environment.GetEnvironmentVariable(key)?.Trim();
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        public async Task SendWelcomeEmailAsync(string to, string userName)
        {
            var subject = "Welcome to MemeStream";
            var body = $"Hello {userName},<br/>Welcome to MemeStream!<br/>We're excited to have you on board.";
            await SendEmailAsync(to, subject, body, true);
        }

        public async Task SendVerificationEmailAsync(string to, string token)
        {
            var frontendUrl = GetEnv("FRONTEND_URL", "http://localhost:5173").TrimEnd('/');
            var subject = "Verify Your Email - MemeStream";
            var verificationLink = $"{frontendUrl}/verify-email?token={token}";
            var body = $@"
                <html>
                <body>
                    <h2>Verify Your Email Address</h2>
                    <p>Please click the link below to verify your email address:</p>
                    <a href='{verificationLink}'>Verify Email</a>
                    <p>Best regards,<br>The MemeStream Team</p>
                </body>
                </html>";

            await SendEmailAsync(to, subject, body, true);
        }

        public async Task SendPasswordResetEmailAsync(string to, string token)
        {
            var frontendUrl = GetEnv("FRONTEND_URL", "http://localhost:5173").TrimEnd('/');
            var subject = "Reset Your Password - MemeStream";
            var resetLink = $"{frontendUrl}/reset-password?token={token}";
            var body = $@"
                <html>
                <body>
                    <h2>Reset Your Password</h2>
                    <p>Please click the link below to reset your password:</p>
                    <a href='{resetLink}'>Reset Password</a>
                    <p>If you did not request a password reset, please ignore this email.</p>
                    <p>Best regards,<br>The MemeStream Team</p>
                </body>
                </html>";

            await SendEmailAsync(to, subject, body, true);
        }
    }
}
