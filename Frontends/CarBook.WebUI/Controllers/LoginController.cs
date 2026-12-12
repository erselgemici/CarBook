using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using CarBook.Dto.LoginDtos;
using CarBook.Dto.RegisterDtos;
using CarBook.WebUI.Models;

namespace CarBook.WebUI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(CreateLoginDto createLoginDto, string? returnUrl)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonSerializer.Serialize(createLoginDto), Encoding.UTF8, "application/json");
            // WebUI veritabanına hiç dokunmuyor, her şey API üzerinden yapılıyor.
            // Eksik: API adresi (https://localhost:7060) bütün controller'larda sabit yazılı;
            // appsettings'e alınıp tek yerden okunmalı.
            var response = await client.PostAsync("https://localhost:7060/api/Login", content);
            if (response.IsSuccessStatusCode)
            {
                var jsonData=await response.Content.ReadAsStringAsync();
                var tokenModel = JsonSerializer.Deserialize<JwtResponseModel>(jsonData, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if(tokenModel != null)
                {
                    JwtSecurityTokenHandler handler= new JwtSecurityTokenHandler();
                    // Token çözülüp içindeki claim'ler (rol, id, kullanıcı adı) okunuyor.
                    // İmza burada doğrulanmıyor; token'ı kendi API'miz ürettiği için ona güveniliyor.
                    var token = handler.ReadJwtToken(tokenModel.Token);
                    var claims=token.Claims.ToList();

                    if (tokenModel.Token != null)
                    {
                        // Token'ın kendisi de claim olarak saklanıyor ki sonraki isteklerde API'ye
                        // Bearer olarak gönderilebilsin (bkz. DefaultController).
                        claims.Add(new Claim("carbooktoken", tokenModel.Token));
                        var claimsIdentity = new ClaimsIdentity(claims, JwtBearerDefaults.AuthenticationScheme);
                        var authProps = new AuthenticationProperties
                        {
                            ExpiresUtc = tokenModel.ExpireDate,
                            IsPersistent = true
                        };

                        await HttpContext.SignInAsync(JwtBearerDefaults.AuthenticationScheme,new ClaimsPrincipal(claimsIdentity), authProps);
                        // Korumalı bir sayfadan girişe yönlendirildiysek (ReturnUrl) oraya geri dönüyoruz.
                        // IsLocalUrl: adres başka bir siteye yönlendirme için kullanılamasın diye.
                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }
                        return RedirectToAction("Index", "Default");
                    }
                }
            }
           
            // Buraya yalnızca giriş başarısız olduğunda düşülüyor (başarılıysa yukarıda redirect var).
            // Önceden sayfa hiçbir şey demeden geri açılıyordu; kullanıcı ne olduğunu anlasın diye mesaj eklendi.
            // Hangi bilginin yanlış olduğu özellikle söylenmiyor (kullanıcı adı tahminini kolaylaştırmamak için).
            ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        // Program.cs'te LogoutPath = "/Login/LogOut/" tanımlıydı ama aksiyon yoktu; çıkış yapılamıyordu.
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(JwtBearerDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Default");
        }
    }
}
