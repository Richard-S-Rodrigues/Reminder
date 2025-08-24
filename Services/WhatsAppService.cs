using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Reminder.Services;

public class WhatsAppService
{
    private readonly string _accountSid;
    private readonly string _authToken;
    private readonly string _fromNumber;
    private readonly string _toNumber; 

    public WhatsAppService(IConfiguration config)
    {
        if (config == null
            || string.IsNullOrEmpty(config["Twilio:AccountSid"])
            || string.IsNullOrEmpty(config["Twilio:AuthToken"])
            || string.IsNullOrEmpty(config["Twilio:FromNumber"])
            || string.IsNullOrEmpty(config["Twilio:ToNumber"]))
        {
            throw new ArgumentException("Twilio configuration is missing.");
        }

        _accountSid = config["Twilio:AccountSid"]!;
        _authToken = config["Twilio:AuthToken"]!;
        _fromNumber = config["Twilio:FromNumber"]!;
        _toNumber = config["Twilio:ToNumber"]!;
        TwilioClient.Init(_accountSid, _authToken);
    }

    public void SendReminder(Models.Reminder reminder)
    {
        MessageResource.Create(
            body: reminder.Message,
            from: new PhoneNumber("whatsapp:" + _fromNumber),
            to: new PhoneNumber("whatsapp:" + _toNumber)
        );
    }
}
