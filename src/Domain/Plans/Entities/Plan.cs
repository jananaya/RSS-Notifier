using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;

namespace Co.Edu.Unimagdalena.RSS.Domain.Plans.Entities;

public partial class Plan
{
    public Guid PlanId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? MaxFeeds { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
