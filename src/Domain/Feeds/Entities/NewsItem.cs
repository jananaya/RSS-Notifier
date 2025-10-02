namespace Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

public partial class NewsItem
{
    public Guid NewsId { get; set; }

    public Guid FeedId { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string Url { get; set; } = null!;

    public DateTime PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Feed Feed { get; set; } = null!;
}
