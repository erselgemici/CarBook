using Microsoft.AspNetCore.SignalR;
using System;

namespace CarBook.WebApi.Hubs
{
    public class CarHub : Hub
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CarHub(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task SendCarCount()
        {
            var client = _httpClientFactory.CreateClient();
            // Hub, araç sayısını almak için kendi API'sine HTTP isteği atıyor ve adres sabit yazılmış.
            // Aynı projede olduğu için IMediator ile doğrudan GetCarCountQuery göndermek daha temiz olurdu.
            var responseMessage = await client.GetAsync("https://localhost:7060/api/Statistics/GetCarCount");
            var value = await responseMessage.Content.ReadAsStringAsync();
            // Bağlı tüm istemcilere "ReceiveCarCount" olayı gönderiliyor; sayfadaki JS bu isimle dinliyor.
            await Clients.All.SendAsync("ReceiveCarCount", value);
        }
    }
}
