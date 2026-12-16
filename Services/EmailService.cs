using sib_api_v3_sdk.Api;
using sib_api_v3_sdk.Client;
using sib_api_v3_sdk.Model;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        private readonly RazorViewRenderer _renderer;

        public EmailService(IConfiguration config,RazorViewRenderer renderer)
        {
            _config = config;
            _renderer = renderer;
        }

        public async System.Threading.Tasks.Task SendOrderConfirmationAsync(Models.Order order, string customerEmail)
        {

            var htmlContent = await _renderer.RenderAsync("OrderConfirmation",order);
            // 1. Configure the client with your API key
            var apiConfig = new Configuration();
            apiConfig.AddApiKey("api-key", _config["Brevo:ApiKey"]);

            // 2. Create the API instance
            var apiInstance = new TransactionalEmailsApi(apiConfig);

            

            // 4. Build the send request
            var sendRequest = new SendSmtpEmail(
                sender: new SendSmtpEmailSender(_config["Brevo:FromName"], _config["Brevo:FromEmail"]),
                to: new List<SendSmtpEmailTo>
                {
                    new SendSmtpEmailTo(customerEmail, $"{order.FirstName} {order.LastName}")
                },
                subject: $"Order #{order.Id} confirmed!",
                htmlContent: htmlContent,
                textContent: $"Hi {order.FirstName}, your order #{order.Id} is confirmed! Delivering to: {order.Address}"
            );

            // 5. Send it
            await apiInstance.SendTransacEmailAsync(sendRequest);
        }
    }
}