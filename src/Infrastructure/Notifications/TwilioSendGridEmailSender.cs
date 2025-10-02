using SendGrid;
using SendGrid.Helpers.Mail;
using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;

namespace Co.Edu.Unimagdalena.RSS.Infrastructure.Notifications
{
    public class TwilioSendGridEmailSender : IEmailSender
    {
        private readonly string _apiKey;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public TwilioSendGridEmailSender(string apiKey, string fromEmail, string fromName)
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            _fromEmail = fromEmail ?? throw new ArgumentNullException(nameof(fromEmail));
            _fromName = fromName ?? "Notifier";
        }

        /// <inheritdoc />
        public async Task SendEmailAsync(string to, string title, string plainTextContent, string htmlContent)
        {
            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("Recipient email must be provided", nameof(to));

            var client = new SendGridClient(_apiKey);
            var from = new EmailAddress(_fromEmail, _fromName);
            var subject = title;
            var toEmail = new EmailAddress(to);

            var msg = MailHelper.CreateSingleEmail(from, toEmail, subject, plainTextContent, htmlContent);

            var response = await client.SendEmailAsync(msg);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Body.ReadAsStringAsync();
                throw new InvalidOperationException(
                    $"Failed to send email to {to}. StatusCode: {response.StatusCode}, Body: {body}"
                );
            }
        }
    }

}
