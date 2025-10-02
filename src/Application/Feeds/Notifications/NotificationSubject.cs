using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;
using System.Reactive.Subjects;

namespace Co.Edu.Unimagdalena.RSS.Application.Feeds.Notifications
{
    public class NotificationSubject : INotificationSubject
    {
        private readonly Subject<NewsItem> _subject = new();

        public IDisposable Subscribe(IObserver<NewsItem> observer)
        {
            return _subject.Subscribe(observer);
        }

        public void Notify(NewsItem newsItem)
        {
            _subject.OnNext(newsItem);
        }
    }
}
