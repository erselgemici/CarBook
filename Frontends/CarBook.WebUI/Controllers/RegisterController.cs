using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using CarBook.Dto.BrandDtos;
using CarBook.Dto.RegisterDtos;

namespace CarBook.WebUI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public RegisterController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult CreateAppUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateRegisterDto createRegisterDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createRegisterDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7060/api/Registers", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index","Login");
            }
            // Kayıt başarısızsa sayfa hiçbir şey demeden geri açılıyordu.
            // API iş kuralı hatalarında (örn. kullanıcı adı alınmış) 400 ile birlikte mesajı da dönüyor; o gösteriliyor.
            var errorText = await responseMessage.Content.ReadAsStringAsync();
            // Düz metin mesaj (BusinessException) aynen gösteriliyor; JSON dönen doğrulama hatalarında genel mesaj veriliyor.
            ViewBag.ErrorMessage = responseMessage.StatusCode == System.Net.HttpStatusCode.BadRequest && !errorText.TrimStart().StartsWith("{")
                ? errorText
                : "Kayıt sırasında bir hata oluştu. Lütfen bilgilerinizi kontrol edip tekrar deneyin.";
            return View();
        }
    }
}
