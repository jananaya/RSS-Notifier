using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

namespace Co.Edu.Unimagdalena.RSS.Application.Feeds.Notifications
{
    public class SMSNotificationObserver : INotificationObserver
    {
        private readonly ISMSSender _smsSender;

        public SMSNotificationObserver(ISMSSender smsSender)
        {
            _smsSender = smsSender;
        }

        public void OnNext(NewsItem value)
        {
            foreach (var subscriber in value.Feed.Subscriptions)
            {
                _smsSender.SendSMSAsync(
                    subscriber.User.PhoneNumber,
                    $"Nueva noticia publicada por {value.Feed.Publisher.Name} en el feed \"{value.Feed.Title}\": {value.Title}\n{value.Url}"
                );
            }
        }

        public void OnError(Exception error) { }
        public void OnCompleted() { }
    }
}
