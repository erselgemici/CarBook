using CarBook.WebUI.Handlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
// Giriş yapan kullanıcının token'ını API isteklerine otomatik ekleyen handler (bkz. ApiTokenHandler).
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ApiTokenHandler>();
builder.Services.ConfigureHttpClientDefaults(http => http.AddHttpMessageHandler<ApiTokenHandler>());

// WebUI tarafında JWT doğrulanmıyor; API'den gelen token cookie içinde saklanıyor.
// Şema adı JwtBearerDefaults olsa da burada yapılan aslında Cookie authentication.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddCookie(JwtBearerDefaults.AuthenticationScheme, opt =>
{
    opt.LoginPath = "/Login/Index/";
    opt.LogoutPath = "/Login/LogOut/";
    // Düzeltildi: "/Pages/AccessDenied/" diye bir sayfa yoktu; yetkisiz kullanıcı 404 görüyordu.
    opt.AccessDeniedPath = "/Default/Index/";
    opt.Cookie.SameSite = SameSiteMode.Strict;
    opt.Cookie.HttpOnly = true;
    opt.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    opt.Cookie.Name = "CarBookJwt";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    // Düzeltildi: Varsayılan controller "Home" idi; site kök adresten açılınca projenin ilk oluşturulduğu
    // şablon sayfası (Welcome) geliyordu. Asıl ana sayfa DefaultController olduğu için varsayılan o yapıldı.
    pattern: "{controller=Default}/{action=Index}/{id?}");

// Area rotası. Admin controller'ları ayrıca [Area] + [Route] attribute'u da kullanıyor.
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
      name: "areas",
      pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );
});

app.Run();
