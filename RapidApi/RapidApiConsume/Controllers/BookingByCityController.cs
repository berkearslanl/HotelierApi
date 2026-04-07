using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RapidApiConsume.Models;
using System.Threading.Tasks;

namespace RapidApiConsume.Controllers
{
    public class BookingByCityController : Controller
    {
        public async Task<IActionResult> Index(string cityId)
        {
            // cityId yoksa direkt lokasyon arama sayfasına yönlendir
            if (string.IsNullOrEmpty(cityId))
            {
                return RedirectToAction("Index", "SearchLocationId");
            }

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://booking-com.p.rapidapi.com/v2/hotels/search?children_ages=5%2C0&adults_number=2&categories_filter_ids=class%3A%3A2%2Cclass%3A%3A4%2Cfree_cancellation%3A%3A1&page_number=0&dest_type=city&children_number=2&order_by=popularity&filter_by_currency=EUR&room_number=1&units=metric&checkin_date=2026-09-18&dest_id={cityId}&locale=en-gb&checkout_date=2026-09-19&include_adjacency=true"),
                Headers =
                {
                    { "x-rapidapi-key", "712dc1f945msh52e24f64c3f962bp126685jsn686cd0552e57" },
                    { "x-rapidapi-host", "booking-com.p.rapidapi.com" },
                },
            };

            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<BookingApiViewModel>(body);
                return View(values.results.ToList());
            }
        }
    }
}