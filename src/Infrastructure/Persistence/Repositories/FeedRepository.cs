using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;
using Microsoft.EntityFrameworkCore;

namespace Co.Edu.Unimagdalena.RSS.Infrastructure.Persistence.Repositories
{
    public class FeedRepository : IFeedRepository
    {
        private readonly UnimagdalenaRssContext _context;

        public FeedRepository(UnimagdalenaRssContext context)
        {
            _context = context;
        }

        public async Task<Feed?> GetByIdAsync(Guid feedId, CancellationToken cancellationToken = default)
        {
            return await _context.Feeds.FirstOrDefaultAsync(u => u.FeedId == feedId, cancellationToken);
        }

        public async Task SaveNewsAsync(NewsItem newsItem, CancellationToken cancellationToken = default)
        {
            await _context.AddAsync(newsItem, cancellationToken);
            _context.SaveChanges();
        }
    }
}
