using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Contracts;
using Twilio.Clients;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Co.Edu.Unimagdalena.RSS.Infrastructure.Notifications
{
    public class TwolioSMSSender : ISMSSender
    {
        private readonly TwilioRestClient _client;
        private readonly string _phoneNumber;

        public TwolioSMSSender(string accountSid, string authToken, string phoneNumber)
        {
            _client = new TwilioRestClient(accountSid, authToken);
            _phoneNumber = phoneNumber;
        }

        public async Task SendSMSAsync(string to, string message)
        {
            await MessageResource.CreateAsync(
                to: new PhoneNumber(to),
                from: new PhoneNumber(_phoneNumber),
                body: message,
                client: _client
            );
        }
    }
}
