using HotelierProject.WebUI.Dtos.FollowersDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
namespace HotelierProject.WebUI.ViewComponents.Dashboard
{
    public class DashboardSocialStatsViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            #region İnstagram Verileri
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://instagram-profile1.p.rapidapi.com/getprofileinfo/murattycedag"),
                Headers =
    {
        { "x-rapidapi-key", "712dc1f945msh52e24f64c3f962bp126685jsn686cd0552e57" },
        { "x-rapidapi-host", "instagram-profile1.p.rapidapi.com" },
    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                ResultInstagramFollowersDto results = JsonConvert.DeserializeObject<ResultInstagramFollowersDto>(body);
                ViewBag.followers = results.followers;
                ViewBag.following = results.following;
            }
            #endregion

            #region Twitter Verileri

            var client2 = new HttpClient();
            var request2 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://twitter241.p.rapidapi.com/user?username=MurattYucedag"),
                Headers =
    {
        { "x-rapidapi-key", "712dc1f945msh52e24f64c3f962bp126685jsn686cd0552e57" },
        { "x-rapidapi-host", "twitter241.p.rapidapi.com" },
    },
            };
            using (var response2 = await client2.SendAsync(request2))
            {
                response2.EnsureSuccessStatusCode();
                var body2 = await response2.Content.ReadAsStringAsync();
                ResultTwitterFollowersDto results2 = JsonConvert.DeserializeObject<ResultTwitterFollowersDto>(body2);
                ViewBag.twfollowers = results2.result.data.user.result.legacy.followers_count;
                ViewBag.twfollowing = results2.result.data.user.result.legacy.friends_count;
            }

            #endregion

            #region Linkedin Verileri
            var client3 = new HttpClient();
            var request3 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://fresh-linkedin-scraper-api.p.rapidapi.com/api/v1/user/follower-and-connection?username=muratyucedag"),
                Headers =
    {
        { "x-rapidapi-key", "712dc1f945msh52e24f64c3f962bp126685jsn686cd0552e57" },
        { "x-rapidapi-host", "fresh-linkedin-scraper-api.p.rapidapi.com" },
    },
            };
            using (var response3 = await client3.SendAsync(request3))
            {
                response3.EnsureSuccessStatusCode();
                var body3 = await response3.Content.ReadAsStringAsync();
                ResultLinkedinFollowersDto results3 = JsonConvert.DeserializeObject<ResultLinkedinFollowersDto>(body3);
                ViewBag.ldfollowers = results3.data.follower_count;
                ViewBag.ldfollowing = results3.data.connection_count;
            }
            #endregion

            return View();
        }
    }
}
