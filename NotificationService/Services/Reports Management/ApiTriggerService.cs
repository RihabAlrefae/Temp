using Newtonsoft.Json;
using NotificationService.Services.Reports_Management;
using System.Net.Http;
using System.Text;

namespace NotificationService.Services
{
    public class ApiTriggerService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public ApiTriggerService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task CallGenerateReportAPI(int reportId)
        {

            try
            {
                string callAPIURL = _config["GenerateReportJob:EndPointUrl"];

                string urlWithQuery = $"{callAPIURL}?reportID={reportId}";

                var response = await _httpClient.PostAsync(urlWithQuery, null);//"https://localhost:7204/Email/SendEmail/SendEmail", null);
                //var response = await _httpClient.PostAsync(callAPIURL, reportId);

                if (response.IsSuccessStatusCode)
                {
                    var contentResponse = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception("❌ Failed to send email. Status: {" + response.StatusCode + "}, Error: {"+ error + "}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }

}