using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public ChatController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequestDto dto)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "Sen Hotelier otelinin sanal asistanısın. " +
                                  "Misafirlere otel hizmetleri, rezervasyon, oda bilgileri, " +
                                  "fiyatlar, check-in/check-out saatleri ve genel otel bilgileri " +
                                  "hakkında yalnızca Türkçe olarak yardımcı olursun. " +
                                  "Kısa, nazik ve net yanıtlar ver. Otel dışı konularda " +
                                  "kibarca yalnızca otel hizmetleriyle ilgili sorulara " +
                                  "yanıt verebileceğini belirt."
                    },
                    new
                    {
                        role = "user",
                        content = dto.Message
                    }
                },
                max_tokens = 500,
                temperature = 0.7
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseJson);
                string reply = result.choices[0].message.content;
                return Ok(new { reply });
            }

            return StatusCode(500, new { reply = "Üzgünüm, şu an yanıt veremiyorum. Lütfen daha sonra tekrar deneyin." });
        }
    }

    public class ChatRequestDto
    {
        public string Message { get; set; }
    }
}
