using System.Net.Http.Headers;

namespace CarBook.WebUI.Handlers
{
    // WebUI'dan API'ye giden her isteğe, giriş yapmış kullanıcının JWT'sini otomatik ekliyor.
    // API'deki yazma işlemleri artık [Authorize(Roles = "Admin")] ile korunduğu için admin
    // sayfalarının hepsinin token göndermesi gerekiyor; tek tek her controller'a yazmak yerine
    // burada tek noktadan yapılıyor (Program.cs'te tüm HttpClient'lara bağlanıyor).
    // Token, giriş sırasında cookie'ye "carbooktoken" claim'i olarak konuyor (bkz. LoginController).
    public class ApiTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApiTokenHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == "carbooktoken")?.Value;
            if (token != null && request.Headers.Authorization == null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return base.SendAsync(request, cancellationToken);
        }
    }
}
