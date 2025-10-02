namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Dtos
{
    public class NewsItemDto
    {
        public Guid Id { get; set; } = default!;
        public string FeedName { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public string Url { get; set; } = default!;
        public string PublishedAt { get; set; } = default!;
    }
}
