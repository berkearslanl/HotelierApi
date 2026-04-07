using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.ViewComponents.Dashboard
{
    public class DashboardActivitiesViewComponent : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardActivitiesViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/DashboardWidgets/GuestCityCounts");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.CityData = "[]";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();
            ViewBag.CityData = string.IsNullOrWhiteSpace(json) ? "[]" : json;

            return View();
        }
    }
}
