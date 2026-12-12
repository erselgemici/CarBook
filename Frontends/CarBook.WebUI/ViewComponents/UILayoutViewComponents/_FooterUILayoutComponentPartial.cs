using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CarBook.Dto.FooterAddressDtos;
using CarBook.Dto.SocialMediaDtos;
using CarBook.Dto.TestimonialDtos;

namespace CarBook.WebUI.ViewComponents.UILayoutViewComponents
{
    public class _FooterUILayoutComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public _FooterUILayoutComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();

            // Footer'daki sosyal medya ikonları sabitti ve linkleri "#" idi.
            // Admin panelinden girilen SocialMedias kayıtları artık burada gösteriliyor.
            ViewBag.socialMedias = new List<ResultSocialMediaDto>();
            var socialResponse = await client.GetAsync("https://localhost:7060/api/SocialMedias");
            if (socialResponse.IsSuccessStatusCode)
            {
                var socialJson = await socialResponse.Content.ReadAsStringAsync();
                ViewBag.socialMedias = JsonConvert.DeserializeObject<List<ResultSocialMediaDto>>(socialJson);
            }

            var responseMessage = await client.GetAsync("https://localhost:7060/api/FooterAddresses");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultFooterAddressDto>>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}
