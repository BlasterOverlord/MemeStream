using System.Net.Http.Json;

namespace MemeStreamApi.services
{
    public class EmailService : IEmailService
    {
        private const string BrevoEmailEndpoint = "https://api.brevo.com/v3/smtp/email";
        private readonly HttpClient _httpClient;
        private readonly ILogger<EmailService> _logger;

        public EmailService(HttpClient httpClient, ILogger<EmailService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            var apiKey = GetEnv("BREVO_API_KEY");
            var senderEmail = GetEnv("SENDER_EMAIL");
            var senderName = GetEnv("SENDER_NAME", "MemeStream");

            if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(senderEmail))
            {
                throw new InvalidOperationException("BREVO_API_KEY and SENDER_EMAIL must be configured in .env.");
            }

            object payload = isHtml
                ? new
                {
                    sender = new { name = senderName, email = senderEmail },
                    to = new[] { new { email = to } },
                    subject,
                    htmlContent = body,
                }
                : new
                {
                    sender = new { name = senderName, email = senderEmail },
                    to = new[] { new { email = to } },
                    subject,
                    textContent = body,
                };

            using var request = new HttpRequestMessage(HttpMethod.Post, BrevoEmailEndpoint);
            request.Headers.Add("api-key", apiKey);
            request.Headers.Add("Accept", "application/json");
            request.Content = JsonContent.Create(payload);

            using var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("Brevo email send failed ({StatusCode}): {Body}", response.StatusCode, errorBody);
                throw new InvalidOperationException($"Failed to send email via Brevo: {response.StatusCode}");
            }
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
