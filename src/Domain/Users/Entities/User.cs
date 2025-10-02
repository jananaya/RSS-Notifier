using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.ValueObjects;
using Co.Edu.Unimagdalena.RSS.Domain.Plans.Entities;
using Co.Edu.Unimagdalena.RSS.Domain.Publishers.Entities;

namespace Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;

public partial class User
{
    public Guid UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public Guid PlanId { get; set; }

    public string Role { get; set; } = null!;

    public virtual Plan Plan { get; set; } = null!;

    public virtual Publisher? Publisher { get; set; }

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
