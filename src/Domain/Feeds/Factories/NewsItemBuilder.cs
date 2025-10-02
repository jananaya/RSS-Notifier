using BuilderGenerator;
using Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Entities;

namespace Co.Edu.Unimagdalena.RSS.Domain.NewsItems.Factories
{
    [BuilderFor(typeof(NewsItem))]
    public partial class NewsItemBuilder
    {
    }
}
