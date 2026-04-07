using HotelierProject.WebUI.Dtos.TestimonialDtos;
using HotelierProject.WebUI.Dtos.SubscribeDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.ViewComponents
{
    public class CommentListViewComponent : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CommentListViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();

            // Testimonial listesi
            var testimonialResponse = await client.GetAsync("http://localhost:5267/api/Testimonials");
            var testimonials = new List<ResultTestimonialDto>();
            if (testimonialResponse.IsSuccessStatusCode)
            {
                var json = await testimonialResponse.Content.ReadAsStringAsync();
                testimonials = JsonConvert.DeserializeObject<List<ResultTestimonialDto>>(json);
            }

            // Abone sayısı
            var subscribeResponse = await client.GetAsync("http://localhost:5267/api/Subscribes");
            var subscribeCount = 0;
            if (subscribeResponse.IsSuccessStatusCode)
            {
                var json = await subscribeResponse.Content.ReadAsStringAsync();
                var subscribes = JsonConvert.DeserializeObject<List<ResultSubscribeDto>>(json);
                subscribeCount = subscribes?.Count ?? 0;
            }

            ViewBag.SubscribeCount = subscribeCount;
            return View(testimonials);
        }
    }
}
