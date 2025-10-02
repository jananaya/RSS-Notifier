using Co.Edu.Unimagdalena.RSS.Application.Common.Contracts;
using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Dtos;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Factories;
using MediatR;

namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Commands.CreateNewsItem
{
    public class CreateNewsItemHandler : IRequestHandler<CreateNewsItemCommand, NewsItemDto>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IFeedRepository _feedRepository;
        private readonly INotificationSubject _notificationSubject;

        public CreateNewsItemHandler(
            ICurrentUserService currentUserService,
            IFeedRepository feedRepository,
            INotificationSubject notificationSubject)
        {
            _currentUserService = currentUserService;
            _feedRepository = feedRepository;
            _notificationSubject = notificationSubject;
        }

        public async Task<NewsItemDto> Handle(CreateNewsItemCommand request, CancellationToken cancellationToken)
        {
            var feed = await _feedRepository.GetByIdAsync(request.FeedId, cancellationToken);

            if (feed == null || feed.PublisherId != _currentUserService.UserId)
            {
                throw new KeyNotFoundException();
            }

            var newsItem = new NewsItemBuilder()
                .WithTitle(request.Title)
                .WithUrl(request.Url)
                .WithContent(request.Content)
                .WithFeedId(feed.FeedId)
                .WithPublishedAt(DateTime.Now)
                .Build();

            await _feedRepository.SaveNewsAsync(newsItem, cancellationToken);

            _notificationSubject.Notify(newsItem);

            return new NewsItemDto
            {
                Id = newsItem.NewsId,
                Title = newsItem.Title,
                Content = newsItem.Content,
                Url = newsItem.Url,
                PublishedAt = newsItem.PublishedAt.ToString()
            };
        }
    }

}
