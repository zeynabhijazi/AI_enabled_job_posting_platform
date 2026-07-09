using Job_Posting_Platform.Models;
using System.Text;
using System.Text.Json;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Job_Posting_Platform.ResumeParser
{
    public class ResumeParserService : IResumeParserService
    {
        private readonly HttpClient _http;
        private readonly string _endpoint;
        private readonly string _apiKey;

        public ResumeParserService(HttpClient http, IConfiguration config)
        {
            _http = http;

            string accountId = config["CloudflareAI:AccountId"];
            string model = config["CloudflareAI:Model"];
            _apiKey = config["CloudflareAI:ApiKey"];

            _endpoint = $"https://api.cloudflare.com/client/v4/accounts/{accountId}/ai/run/{model}";
        }

        public async Task<ParsedResumeDto> ParseAsync(IFormFile file)
        {
            string text = ExtractResumeText(file).Replace(",", " - ");

            var payload = new
            {
                messages = new[]
                {
                    new {
                        role = "user",
                        content =
"Extract resume information and return ONLY a valid JSON object.\n" +
"No explanations, no markdown, no comments, no text before or after the JSON.\n\n" +

"FORMAT RULES:\n" +
"- Experience array: items are short strings like 'Role at Company (Years)'\n" +
"- Education array: items are short strings combining degree, school, year\n" +
"- Skills: short names only\n" +
"- Keep output concise\n" +
"- Always include the fields below\n\n" +

"REQUIRED JSON STRUCTURE:\n" +
"{\n" +
"  \"fullName\": \"John Doe\",\n" +
"  \"email\": \"john@email.com\",\n" +
"  \"phone\": \"123-456-7890\",\n" +
"  \"linkedIn\": \"url\",\n" +
"  \"portfolio\": \"url\",\n" +
"  \"education\": [\"BS Computer Science - Stanford (2020)\"],\n" +
"  \"skills\": [\"Python\", \"Java\", \"SQL\"],\n" +
"  \"experience\": [\"Software Engineer at Google (2020-2023)\"],\n" +
"  \"cvScore\": 70,\n" +
"  \"recommendations\": [\"Improve formatting\", \"Add measurable achievements\"]\n" +
"}\n\n" +

"IMPORTANT:\n" +
"- If any information is missing, infer or leave empty strings\n" +
"- Always include cvScore and recommendations\n" +
"- recommendations must be a short array of 1–5 tips\n" +
"- Output must remain a valid JSON object\n\n" +

"Resume Text:\n" + text


        }
    }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            request.Headers.Add("Authorization", $"Bearer {_apiKey}");
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            var json = JsonDocument.Parse(body);
            var rawText = json.RootElement
                .GetProperty("result")
                .GetProperty("response")
                .GetString();

            string cleaned = ExtractJsonOnly(rawText);

            ParsedResumeDto dto;

            try
            {
                dto = JsonSerializer.Deserialize<ParsedResumeDto>(cleaned, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                throw new Exception("AI returned invalid JSON:\n\n" + cleaned);
            }

            // store clean JSON so controller can extract extra fields
            dto.RawJson = cleaned;

            return dto;
        }

        private string ExtractJsonOnly(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "{}";

            int start = text.IndexOf('{');
            int end = text.LastIndexOf('}');

            if (start < 0 || end < 0 || end < start)
                return "{}";

            try
            {
                return text.Substring(start, end - start + 1);
            }
            catch
            {
                return "{}";
            }
        }

        private string ExtractResumeText(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName).ToLower();

            return extension switch
            {
                ".pdf" => ExtractPdfText(file),
                ".docx" => ExtractDocxText(file),
                _ => throw new Exception("Unsupported file type. Please upload PDF or DOCX.")
            };
        }

        private string ExtractPdfText(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var pdf = PdfDocument.Open(stream);

            var sb = new StringBuilder();
            foreach (Page page in pdf.GetPages())
                sb.AppendLine(page.Text);

            return sb.ToString();
        }

        private string ExtractDocxText(IFormFile file)
        {
            using var mem = new MemoryStream();
            file.CopyTo(mem);

            using var doc = WordprocessingDocument.Open(mem, false);
            var body = doc.MainDocumentPart?.Document?.Body;

            if (body == null)
                return string.Empty;

            var sb = new StringBuilder();

            foreach (var paragraph in body.Elements<Paragraph>())
                sb.AppendLine(paragraph.InnerText);

            return sb.ToString();
        }
    }
}
