using HotelierProject.WebUI.Dtos.SubscribeDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.ViewComponents.Header
{
    public class HeaderNotificationViewComponent : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HeaderNotificationViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/Subscribes");

            if (!response.IsSuccessStatusCode)
                return View(new List<ResultSubscribeDto>());

            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultSubscribeDto>>(json);
            values ??= new List<ResultSubscribeDto>();

            ViewBag.subscribeCount = values.Count;
            return View(values.Count > 3 ? values.GetRange(0, 3) : values);
        }
    }
}
