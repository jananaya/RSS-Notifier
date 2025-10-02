namespace Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts
{
    public interface ISMSSender
    {
        Task SendSMSAsync(string to, string message);
    }
}
