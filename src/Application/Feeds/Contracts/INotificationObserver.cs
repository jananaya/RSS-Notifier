using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts
{
    public interface INotificationObserver : IObserver<NewsItem>
    {
    }
}
