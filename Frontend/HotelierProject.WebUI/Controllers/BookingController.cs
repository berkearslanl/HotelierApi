using HotelierProject.WebUI.Dtos.BookingDtos;
using HotelierProject.WebUI.Dtos.SubscribeDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.Controllers
{
    [AllowAnonymous]
    public class BookingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BookingController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult _NewsletterPartial()
        {
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> _NewsletterPartial(CreateSubscribeDto createSubscribeDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createSubscribeDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5267/api/Subscribes", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Booking");
            }
            return View();
        }
        [HttpGet]
        public PartialViewResult AddBooking()
        {
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> AddBooking(CreateBookingDto createBookingDto)
        {
            createBookingDto.Status = "Onay Bekliyor";

            var bookingApiDto = new
            {
                createBookingDto.Name,
                createBookingDto.Mail,
                CheckIn = DateTime.Parse(createBookingDto.CheckIn),
                CheckOut = DateTime.Parse(createBookingDto.CheckOut),
                createBookingDto.AdultCount,
                createBookingDto.ChildCount,
                createBookingDto.RoomCount,
                createBookingDto.SpecialRequest,
                createBookingDto.Status
            };

            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(bookingApiDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5267/api/Bookings", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Main");
            }
            return View();
        }

    }
}
