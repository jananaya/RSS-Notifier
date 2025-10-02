using Co.Edu.Unimagdalena.RSS.Application.Common.Contracts;
using Co.Edu.Unimagdalena.RSS.Application.Feeds.Notifications;
using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Co.Edu.Unimagdalena.RSS.Application.Users.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;
using Co.Edu.Unimagdalena.RSS.Infrastructure.Identity;
using Co.Edu.Unimagdalena.RSS.Infrastructure.Notifications;
using Co.Edu.Unimagdalena.RSS.Infrastructure.Persistence;
using Co.Edu.Unimagdalena.RSS.Infrastructure.Persistence.Repositories;
using Co.Edu.Unimagdalena.RSS.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace Co.Edu.Unimagdalena.RSS.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITokenProvider, TokenProvider>();

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFeedRepository, FeedRepository>();

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.AddSingleton<INotificationSubject, NotificationSubject>();

            var twolioSMSSID = configuration["TwolioSMS:AccountSID"];
            var twolioSMSAuthToken = configuration["TwolioSMS:AuthToken"];
            var twolioSMSPhoneNumber = configuration["TwolioSMS:PhoneNumber"];
            var twolioEmailApiKey = configuration["TwolioSandgrid:ApiKey"];
            var twolioEmailFromEmail = configuration["TwolioSandgrid:FromEmail"];

            services.AddTransient<ISMSSender>(_ =>
                new TwolioSMSSender(twolioSMSSID!, twolioSMSAuthToken!, twolioSMSPhoneNumber!));

            services.AddTransient<IEmailSender>(_ =>
                new TwilioSendGridEmailSender(twolioEmailApiKey!, twolioEmailFromEmail!, null!));

            services.AddTransient<IObserver<NewsItem>, SMSNotificationObserver>();
            services.AddTransient<IObserver<NewsItem>, EmailNotificationObserver>();

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });
            services.AddTransient<DbContext, UnimagdalenaRssContext>();
            services.AddDbContext<UnimagdalenaRssContext>(options =>
            {
                var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ??
                           configuration.GetConnectionString("UnimagdalenaRssContext");

                options.UseSqlServer(connectionString ?? throw new ArgumentNullException("UnimagdalenaRssContext"))
                    .LogTo(Console.WriteLine, LogLevel.Information);
                options.UseLazyLoadingProxies();
            });

            return services;
        }

        public static IApplicationBuilder UseNotificationObservers(this IApplicationBuilder app)
        {
            var subject = app.ApplicationServices.GetRequiredService<INotificationSubject>();
            var observers = app.ApplicationServices.GetServices<IObserver<NewsItem>>();

            foreach (var observer in observers)
            {
                subject.Subscribe(observer);
            }

            return app;
        }
    }
}
