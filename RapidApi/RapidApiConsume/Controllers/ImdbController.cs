using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using RapidApiConsume.Models;
using Newtonsoft.Json;
namespace RapidApiConsume.Controllers
{
    public class ImdbController : Controller
    {
        public async Task<IActionResult> Index()
        {
            List<ApiImdbViewModel> apiImdbViewModels = new List<ApiImdbViewModel>();

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/"),
                Headers =
                {
                    { "x-rapidapi-key", "712dc1f945msh52e24f64c3f962bp126685jsn686cd0552e57" },
                    { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
                },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                apiImdbViewModels = JsonConvert.DeserializeObject<List<ApiImdbViewModel>>(body);
                return View(apiImdbViewModels);
            }
            return View();
        }
    }
}
