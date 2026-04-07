using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.ViewComponents.Dashboard
{
    public class DashboardStatsViewComponent : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardStatsViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/DashboardWidgets/StaffCount");
            var json = await response.Content.ReadAsStringAsync();
            ViewBag.staffCount = json;

            var response2 = await client.GetAsync("http://localhost:5267/api/DashboardWidgets/BookingCount");
            var json2 = await response2.Content.ReadAsStringAsync();
            ViewBag.bookingCount = json2;

            var response3 = await client.GetAsync("http://localhost:5267/api/DashboardWidgets/AppUserCount");
            var json3 = await response3.Content.ReadAsStringAsync();
            ViewBag.userCount = json3;

            var response4 = await client.GetAsync("http://localhost:5267/api/DashboardWidgets/RoomCount");
            var json4 = await response4.Content.ReadAsStringAsync();
            ViewBag.roomCount = json4;
            return View();
        }
    }
}
