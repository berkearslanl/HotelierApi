using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.Controllers
{
    [AllowAnonymous]
    public class ChatBotController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ChatBotController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatBotMessageDto dto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(new { message = dto.Message });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("http://localhost:5267/api/Chat", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return Content(responseJson, "application/json");
            }

            return Json(new { reply = "Üzgünüm, şu an yanıt veremiyorum. Lütfen daha sonra tekrar deneyin." });
        }
    }

    public class ChatBotMessageDto
    {
        public string Message { get; set; }
    }
}
