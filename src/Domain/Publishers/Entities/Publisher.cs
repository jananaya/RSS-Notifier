using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;
using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;

namespace Co.Edu.Unimagdalena.RSS.Domain.Publishers.Entities;

public partial class Publisher
{
    public Guid PublisherId { get; set; }

    public string Name { get; set; } = null!;

    public string? WebsiteUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Feed> Feeds { get; set; } = new List<Feed>();

    public virtual User PublisherNavigation { get; set; } = null!;
}
