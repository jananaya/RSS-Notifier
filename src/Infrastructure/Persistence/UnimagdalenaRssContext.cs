using Co.Edu.Unimagdalena.RSS.Domain.Plans.Entities;
using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;
using Co.Edu.Unimagdalena.RSS.Domain.Publishers.Entities;
using Microsoft.EntityFrameworkCore;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.ValueObjects;

namespace Co.Edu.Unimagdalena.RSS.Infrastructure.Persistence;

public partial class UnimagdalenaRssContext : DbContext
{
    public UnimagdalenaRssContext()
    {
    }

    public UnimagdalenaRssContext(DbContextOptions<UnimagdalenaRssContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Feed> Feeds { get; set; }

    public virtual DbSet<NewsItem> NewsItems { get; set; }

    public virtual DbSet<Plan> Plans { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Feed>(entity =>
        {
            entity.HasKey(e => e.FeedId).HasName("PK__Feeds__1586DF55225A5AFD");

            entity.Property(e => e.FeedId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Url).HasMaxLength(500);

            entity.HasOne(d => d.Publisher).WithMany(p => p.Feeds)
                .HasForeignKey(d => d.PublisherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Feeds_Publishers");
        });

        modelBuilder.Entity<NewsItem>(entity =>
        {
            entity.HasKey(e => e.NewsId).HasName("PK__NewsItem__954EBDF3259E3F3A");

            entity.Property(e => e.NewsId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.Url).HasMaxLength(500);

            entity.HasOne(d => d.Feed).WithMany(p => p.NewsItems)
                .HasForeignKey(d => d.FeedId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NewsItems_Feeds");
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__Plans__755C22B72D085E1A");

            entity.Property(e => e.PlanId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.Property(e => e.PublisherId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.WebsiteUrl).HasMaxLength(255);

            entity.HasOne(d => d.PublisherNavigation).WithOne(p => p.Publisher)
                .HasForeignKey<Publisher>(d => d.PublisherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Publishers_Users");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PK__Subscrip__9A2B249D8AA3360D");

            entity.HasIndex(e => new { e.UserId, e.FeedId }, "UQ_User_Feed").IsUnique();

            entity.Property(e => e.SubscriptionId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.SubscribedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Feed).WithMany(p => p.Subscriptions)
                .HasForeignKey(d => d.FeedId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subscriptions_Feeds");

            entity.HasOne(d => d.User).WithMany(p => p.Subscriptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subscriptions_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CFFCAFFC2");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4302CA70A").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105345FE28599").IsUnique();

            entity.Property(e => e.UserId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(100);
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValue("User");
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Plan).WithMany(p => p.Users)
                .HasForeignKey(d => d.PlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Plans");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
