using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.ValueObjects;
using Co.Edu.Unimagdalena.RSS.Domain.Publishers.Entities;

namespace Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

public partial class Feed
{
    public Guid FeedId { get; set; }

    public string Title { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string? Description { get; set; }

    public Guid PublisherId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<NewsItem> NewsItems { get; set; } = new List<NewsItem>();

    public virtual Publisher Publisher { get; set; } = null!;

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
