using com.sun.codemodel.@internal;
using System.Text;
using System.Text.Json;

namespace Job_Posting_Platform.Services
{
    public class AiService
    {
        private readonly HttpClient _http;
        private readonly string _endpoint;
        private readonly string _apiKey;

        public AiService(HttpClient http, IConfiguration config)
        {
            _http = http;

            string accountId = config["CloudflareAI:AccountId"];
            string model = config["CloudflareAI:Model"];
            _apiKey = config["CloudflareAI:ApiKey"];

            _endpoint = $"https://api.cloudflare.com/client/v4/accounts/{accountId}/ai/run/{model}";
        }

        public async Task<string> EnhanceAsync(string text)
        {
            var payload = new
            {
                messages = new[]
    {
        new {
            role = "user",
            content =
                "Rewrite the following job description in a professional tone. " +
                "Do NOT add introductions, explanations, notes, disclaimers, or sentences like 'Here is the rewritten version.' " +
                "Output ONLY the improved job description text. No markdown, no bold, no headings unless they are part of the rewritten content.\n\n" +
                text
        }
    }
            };


            var request = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            request.Headers.Add("Authorization", $"Bearer {_apiKey}");

            request.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _http.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            var json = JsonDocument.Parse(body);

            return json.RootElement
                .GetProperty("result")
                .GetProperty("response")
                .GetString();
        }


    }
}
