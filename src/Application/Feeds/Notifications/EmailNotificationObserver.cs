using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

namespace Co.Edu.Unimagdalena.RSS.Application.Feeds.Notifications
{
    public class EmailNotificationObserver : INotificationObserver
    {
        private readonly IEmailSender _emailSender;

        public EmailNotificationObserver(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public void OnNext(NewsItem value)
        {
            foreach (var subscriber in value.Feed.Subscriptions)
            {
                var subject = $"Nueva noticia publicada: {value.Title}";

                var plainTextContent =
                    $"Nueva noticia publicada por {value.Feed.Publisher.Name} en el feed \"{value.Feed.Title}\": {value.Title}\n{value.Url}";

                var htmlContent = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333;'>
                        <h2 style='color:#2c3e50;'>Nueva noticia publicada</h2>
                        <p><strong>Publicador:</strong> {value.Feed.Publisher.Name}</p>
                        <p><strong>Feed:</strong> {value.Feed.Title}</p>
                        <p><strong>Título:</strong> {value.Title}</p>
                        <p>
                            <a href='{value.Url}' style='color:#1a73e8;'>Leer más aquí</a>
                        </p>
                        <hr style='border:0; border-top:1px solid #eee; margin:20px 0;'/>
                        <p style='font-size:12px; color:#777;'>Este mensaje fue enviado automáticamente por RSS Notifier.</p>
                    </body>
                    </html>";

                _emailSender.SendEmailAsync(subscriber.User.Email, subject, plainTextContent, htmlContent);
            }
        }

        public void OnError(Exception error) { }
        public void OnCompleted() { }
    }

}
