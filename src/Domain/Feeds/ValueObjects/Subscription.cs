using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;
using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;

namespace Co.Edu.Unimagdalena.RSS.Domain.NewsItems.ValueObjects;

public partial class Subscription
{
    public Guid SubscriptionId { get; set; }

    public Guid UserId { get; set; }

    public Guid FeedId { get; set; }

    public DateTime SubscribedAt { get; set; }

    public virtual Feed Feed { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
