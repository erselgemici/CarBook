using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using CarBook.Dto.LocationDtos;

namespace CarBook.WebUI.Controllers
{
    public class DefaultController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public DefaultController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Düzeltildi: Lokasyonlar yalnızca Admin token'ı varken yükleniyordu; giriş yapmamış ziyaretçide
            // dropdown boş kalıp sayfa hata veriyordu. Lokasyon listesi artık API'de herkese açık,
            // token gerekiyorsa ApiTokenHandler kendisi ekliyor.
            List<SelectListItem> values2 = new List<SelectListItem>();
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7060/api/Locations");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultLocationDto>>(jsonData);
                values2 = (from x in values
                           select new SelectListItem
                           {
                               Text = x.Name,
                               Value = x.LocationID.ToString()
                           }).ToList();
            }
            // API'ye ulaşılamasa bile boş liste veriliyor ki view'daki DropDownListFor hata vermesin.
            ViewBag.v = values2;
            return View();
        }

        [HttpPost]
        public IActionResult Index(string book_pick_date, string book_off_date,string time_pick,string time_off,string locationID)
        {
            // Form verisi bir sonraki sayfaya (RentACarList) TempData ile taşınıyor.
            // TempData bir kez okunduktan sonra siliniyor.
            TempData["bookpickdate"] = book_pick_date;
            TempData["bookoffdate"] = book_off_date;
            TempData["timepick"] = time_pick;
            TempData["timeoff"] = time_off;
            TempData["locationID"] = locationID;
            // Lokasyon artık adresle de gidiyor (/RentACarList/Index/3). Sadece TempData'ya güvenince
            // sayfa ikinci kez istendiğinde değer kayboluyor ve RentACarList hata veriyordu.
            return RedirectToAction("Index", "RentACarList", new { id = locationID });
        }

    }
}
