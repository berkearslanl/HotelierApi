using HotelierProject.WebUI.Dtos.ContactDtos;
using HotelierProject.WebUI.Dtos.SendMessageDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.Controllers
{
    public class ContactAdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ContactAdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        private async Task SetMailCountsAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var inboxResponse = await client.GetAsync("http://localhost:5267/api/Contacts");
            if (inboxResponse.IsSuccessStatusCode)
            {
                var json = await inboxResponse.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultContactDto>>(json);
                ViewBag.InboxCount = values?.Count ?? 0;
            }
            else ViewBag.InboxCount = 0;

            var sendBoxResponse = await client.GetAsync("http://localhost:5267/api/SendMessages");
            if (sendBoxResponse.IsSuccessStatusCode)
            {
                var json = await sendBoxResponse.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultSendMessageDto>>(json);
                ViewBag.SendBoxCount = values?.Count ?? 0;
            }
            else ViewBag.SendBoxCount = 0;
        }

        //gelen kutusu
        public async Task<IActionResult> Index()
        {
            await SetMailCountsAsync();
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/Contacts");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultContactDto>>(json);
                return View(values);
            }
            return View();
        }
        //giden kutusu
        public async Task<IActionResult> SendBox()
        {
            await SetMailCountsAsync();
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/SendMessages");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultSendMessageDto>>(json);
                return View(values);
            }
            return View();
        }
        //gelen kutusu mesaj detayı
        public async Task<IActionResult> MessageDetails(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5267/api/Contacts/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<GetContactByIdDto>(json);
                return View(values);
            }
            return View();
        }
        //gönderilen mesajların detayı
        public async Task<IActionResult> SendboxMessageDetails(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5267/api/SendMessages/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<GetSendMessageByIdDto>(json);
                return View(values);
            }
            return View();
        }
        //silme
        public async Task<IActionResult> DeleteContact(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5267/api/Contacts?id={id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        //mesaj g�nderme
        [HttpGet]
        public async Task<IActionResult> AddSendMessage()
        {
            await SetMailCountsAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddSendMessage(CreateSendMessageDto createSendMessageDto)
        {
            createSendMessageDto.SenderMail = "admin@gmail.com";
            createSendMessageDto.SenderName = "Admin";
            createSendMessageDto.Date = DateTime.Parse(DateTime.Now.ToShortDateString());
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createSendMessageDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5267/api/SendMessages", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("SendBox");
            }
            return View();
        }
    }
}
