using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Dtos;
using FluentValidation;
using MediatR;

namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Commands.CreateNewsItem
{
    public class CreateNewsItemCommand : IRequest<NewsItemDto>
    {
        public Guid FeedId { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public string Url { get; set; } = default!;
    }

    public class CreateNewsItemCommandValidator : AbstractValidator<CreateNewsItemCommand>
    {
        public CreateNewsItemCommandValidator()
        {
            RuleFor(x => x.FeedId)
                .NotEmpty().WithMessage("FeedId is required.")
                .Must(id => id != Guid.Empty).WithMessage("FeedId must be a valid GUID.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.");

            RuleFor(x => x.Url)
                .NotEmpty().WithMessage("Url is required.")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out var result)
                             && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps))
                .WithMessage("Url must be a valid URL.");
        }
    }
}
