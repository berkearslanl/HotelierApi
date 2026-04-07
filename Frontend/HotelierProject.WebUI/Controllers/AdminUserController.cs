using HotelierProject.WebUI.Dtos.AppUserDtos;
using HotelierProject.WebUI.Dtos.WorkLocationDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.Controllers
{
    public class AdminUserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminUserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/AppUsers/GetUsersWithLocation");
            if (!response.IsSuccessStatusCode)
                return View(new List<ResultAppUserDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultAppUserDto>>(json);
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> AddUser()
        {
            ViewData["Title"] = "Yeni Kullanıcı Ekle";

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5267/api/WorkLocations");
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultWorkLocationDto>>(json);
            ViewBag.locations = values.Select(x => new SelectListItem
            {
                Text = x.WorkLocationName + " - " + x.WorkLocationCity,
                Value = x.WorkLocationId.ToString()
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(CreateAppUserDto dto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("http://localhost:5267/api/AppUsers", content);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateUser(int id)
        {
            ViewData["Title"] = "Kullanıcı Düzenle";
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5267/api/AppUsers/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            var json = await response.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<UpdateAppUserDto>(json);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(UpdateAppUserDto dto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync("http://localhost:5267/api/AppUsers", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteUser(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"http://localhost:5267/api/AppUsers?id={id}");
            return RedirectToAction("Index");
        }
    }
}
