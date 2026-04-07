using HotelierProject.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardWidgetsController : ControllerBase
    {
        private readonly IStaffService _staffService;
        private readonly IBookingService _bookingService;
        private readonly IAppUserService _appUserService;
        private readonly IRoomService _roomService;
        private readonly IGuestService _guestService;

        public DashboardWidgetsController(IStaffService staffService, IBookingService bookingService, IAppUserService appUserService, IRoomService roomService, IGuestService guestService)
        {
            _staffService = staffService;
            _bookingService = bookingService;
            _appUserService = appUserService;
            _roomService = roomService;
            _guestService = guestService;
        }
        [HttpGet("StaffCount")]
        public IActionResult StaffCount()
        {
            var values = _staffService.TGetStaffCount();
            return Ok(values);
        }
        [HttpGet("BookingCount")]
        public IActionResult BookingCount()
        {
            var values = _bookingService.TGetBookingCount();
            return Ok(values);
        }
        [HttpGet("AppUserCount")]
        public IActionResult AppUserCount()
        {
            var values = _appUserService.TAppUserCount();
            return Ok(values);
        }
        [HttpGet("RoomCount")]
        public IActionResult RoomCount()
        {
            var values = _roomService.TRoomCount();
            return Ok(values);
        }

        [HttpGet("ApprovedBookingCount")]
        public IActionResult ApprovedBookingCount()
        {
            return Ok(_bookingService.TGetApprovedBookingCount());
        }

        [HttpGet("WaitingBookingCount")]
        public IActionResult WaitingBookingCount()
        {
            return Ok(_bookingService.TGetWaitingBookingCount());
        }

        [HttpGet("CancelledBookingCount")]
        public IActionResult CancelledBookingCount()
        {
            return Ok(_bookingService.TGetCancelledBookingCount());
        }

        [HttpGet("Last6MonthsBookings")]
        public IActionResult Last6MonthsBookings()
        {
            var counts = _bookingService.TGetLast6MonthsBookingCounts();
            var now = DateTime.Now;
            var labels = Enumerable.Range(0, 6)
                .Select(i => now.AddMonths(i - 5).ToString("MMM yyyy", new System.Globalization.CultureInfo("tr-TR")))
                .ToList();
            return Ok(new { labels, counts });
        }

        // Türkçe karakterleri ASCII'ye normalize eder (İ→I, ş→s vs.)
        private static string NormalizeCity(string s) =>
            (s ?? "").Trim()
            .Replace("İ", "I").Replace("ı", "i")
            .Replace("Ş", "S").Replace("ş", "s")
            .Replace("Ğ", "G").Replace("ğ", "g")
            .Replace("Ü", "U").Replace("ü", "u")
            .Replace("Ö", "O").Replace("ö", "o")
            .Replace("Ç", "C").Replace("ç", "c")
            .ToUpperInvariant();

        [HttpGet("GuestCityCounts")]
        public IActionResult GuestCityCounts()
        {
            // Şehir adı → {lat, lng} koordinat eşlemesi
            var cityCoords = new Dictionary<string, (double Lat, double Lng)>(StringComparer.OrdinalIgnoreCase)
            {
                {"Adana",(37.00,35.32)},{"Adıyaman",(37.76,38.27)},{"Afyon",(38.75,30.55)},{"Afyonkarahisar",(38.75,30.55)},
                {"Ağrı",(39.72,43.05)},{"Amasya",(40.65,35.83)},{"Ankara",(39.92,32.85)},{"Antalya",(36.90,30.69)},
                {"Artvin",(41.18,41.81)},{"Aydın",(37.84,27.84)},{"Balıkesir",(39.64,27.88)},{"Bilecik",(40.14,29.97)},
                {"Bingöl",(38.88,40.49)},{"Bitlis",(38.40,42.11)},{"Bolu",(40.73,31.60)},{"Burdur",(37.72,30.29)},
                {"Bursa",(40.18,29.06)},{"Çanakkale",(40.15,26.41)},{"Çankırı",(40.60,33.61)},{"Çorum",(40.54,34.95)},
                {"Denizli",(37.77,29.09)},{"Diyarbakır",(37.91,40.23)},{"Edirne",(41.67,26.56)},{"Elazığ",(38.67,39.22)},
                {"Erzincan",(39.75,39.49)},{"Erzurum",(39.90,41.27)},{"Eskişehir",(39.78,30.52)},{"Gaziantep",(37.06,37.38)},
                {"Giresun",(40.91,38.38)},{"Gümüşhane",(40.46,39.48)},{"Hakkari",(37.57,43.74)},{"Hatay",(36.40,36.35)},
                {"Isparta",(37.76,30.55)},{"Mersin",(36.81,34.63)},{"İçel",(36.81,34.63)},
                {"İstanbul",(41.01,28.95)},{"Istanbul",(41.01,28.95)},
                {"İzmir",(38.42,27.14)},{"Izmir",(38.42,27.14)},
                {"Kars",(40.61,43.10)},{"Kastamonu",(41.37,33.77)},{"Kayseri",(38.73,35.49)},
                {"Kırklareli",(41.73,27.22)},{"Kırşehir",(39.14,34.16)},{"Kocaeli",(40.85,29.88)},
                {"Konya",(37.87,32.49)},{"Kütahya",(39.42,29.98)},{"Malatya",(38.35,38.31)},
                {"Manisa",(38.61,27.43)},{"Kahramanmaraş",(37.58,36.94)},{"Mardin",(37.31,40.73)},
                {"Muğla",(37.21,28.36)},{"Muş",(38.74,41.49)},{"Nevşehir",(38.62,34.71)},
                {"Niğde",(37.97,34.68)},{"Ordu",(40.98,37.88)},{"Rize",(41.02,40.52)},
                {"Sakarya",(40.77,30.40)},{"Samsun",(41.28,36.33)},{"Siirt",(37.93,41.94)},
                {"Sinop",(42.02,35.15)},{"Sivas",(39.74,37.02)},{"Tekirdağ",(40.97,27.51)},
                {"Tokat",(40.31,36.55)},{"Trabzon",(41.00,39.72)},{"Tunceli",(39.11,39.55)},
                {"Şanlıurfa",(37.16,38.79)},{"Urfa",(37.16,38.79)},{"Uşak",(38.67,29.40)},
                {"Van",(38.49,43.38)},{"Yozgat",(39.82,34.80)},{"Zonguldak",(41.45,31.80)},
                {"Aksaray",(38.37,33.98)},{"Bayburt",(40.25,40.22)},{"Karaman",(37.18,33.22)},
                {"Kırıkkale",(39.84,33.51)},{"Batman",(37.88,41.13)},{"Şırnak",(37.52,42.46)},
                {"Bartın",(41.63,32.34)},{"Ardahan",(41.11,42.70)},{"Iğdır",(39.92,44.04)},
                {"Yalova",(40.65,29.27)},{"Karabük",(41.20,32.62)},{"Kilis",(36.72,37.12)},
                {"Osmaniye",(37.07,36.25)},{"Düzce",(40.84,31.16)}
            };

            var cityCounts = _guestService.TGetGuestCityCounts();

            // Normalize edilmiş sözlük oluştur: "ISTANBUL" → (lat, lng)
            // Duplicate normalize key'leri atla (İstanbul ve Istanbul gibi)
            var normalizedCoords = new Dictionary<string, (double Lat, double Lng)>();
            foreach (var kv in cityCoords)
            {
                var key = NormalizeCity(kv.Key);
                if (!normalizedCoords.ContainsKey(key))
                    normalizedCoords[key] = kv.Value;
            }

            var result = cityCounts
                .Select(c => new { original = c.Key, normalized = NormalizeCity(c.Key), count = c.Value })
                .Where(c => normalizedCoords.ContainsKey(c.normalized))
                .Select(c => new
                {
                    city = c.original,
                    count = c.count,
                    lat = normalizedCoords[c.normalized].Lat,
                    lng = normalizedCoords[c.normalized].Lng
                }).ToList();

            return Ok(result);
        }
    }
}
