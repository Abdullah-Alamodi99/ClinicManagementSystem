using ClinicManagement.Utility.Settings;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net.Mail;

namespace ClinicManagement.Utility
{
    public class EmailSender : IEmailSender
    {
        private readonly SendGridSettings _settings;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IOptions<SendGridSettings> options, ILogger<EmailSender> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _settings = options?.Value ?? throw new ArgumentNullException(nameof(options));

            if (string.IsNullOrWhiteSpace(_settings.SecretKey))
                throw new InvalidOperationException("SendGrid:SecretKey is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.FromEmail))
                throw new InvalidOperationException("SendGrid:FromEmail is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.FromName))
                _settings.FromName = _settings.FromEmail;

            _logger.LogDebug("EmailSender configured with FromEmail: {FromEmail}", _settings.FromEmail);
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Recipient email is required.", nameof(email));

            try
            {
                var addr = new MailAddress(email); // Validate email format
            }
            catch
            {
                throw new ArgumentException("Invalid email format", nameof(email));
            }

            try
            {
                var client = new SendGridClient(_settings.SecretKey);
                var from = new EmailAddress(_settings.FromEmail, _settings.FromName);
                var to = new EmailAddress(email);
                var plainText = StripHtml(htmlMessage);

                var message = MailHelper.CreateSingleEmail(from, to, subject ?? string.Empty, plainText, htmlMessage ?? string.Empty);

                var response = await client.SendEmailAsync(message);

                if (response.StatusCode != System.Net.HttpStatusCode.Accepted)
                {
                    var responseBody = await response.Body.ReadAsStringAsync();
                    _logger.LogError("SendGrid failed to send email to {Email}. Status: {Status}, Body: {Body}",
                        email, response.StatusCode, responseBody);
                    throw new InvalidOperationException($"SendGrid request failed with status code {response.StatusCode}. Body: {responseBody}");
                }

                _logger.LogInformation("Email sent to {Email} via SendGrid. Status: {Status}", email, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while sending email to {Email}", email);
                throw;
            }
        }

        private static string StripHtml(string html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            var array = new char[html.Length];
            int arrayIndex = 0;
            bool inside = false;

            foreach (var @let in html)
            {
                if (@let == '<') { inside = true; continue; }
                if (@let == '>') { inside = false; continue; }
                if (!inside) { array[arrayIndex++] = @let; }
            }

            return new string(array, 0, arrayIndex).Trim();
        }
    }
}
