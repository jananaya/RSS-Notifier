namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string title, string plainTextContent, string htmlContent);
    }
}
