using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts
{
    public interface IFeedRepository
    {
        Task<Feed?> GetByIdAsync(Guid feedId, CancellationToken cancellationToken = default);
        Task SaveNewsAsync(NewsItem newsItem, CancellationToken cancellationToken = default);
    }
}
