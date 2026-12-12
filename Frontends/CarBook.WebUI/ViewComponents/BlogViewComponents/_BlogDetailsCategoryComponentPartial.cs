using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CarBook.Dto.BlogDtos;
using CarBook.Dto.CategoryDtos;

namespace CarBook.WebUI.ViewComponents.BlogViewComponents
{
    public class _BlogDetailsCategoryComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public _BlogDetailsCategoryComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7060/api/Categories");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);

                // View'da sayı sabit (0) yazıyordu. Kategori endpoint'i yazı sayısı dönmediği için
                // blog listesi ayrıca çekilip kategoriye göre sayılıyor.
                // İleride API'ye "kategori + yazı sayısı" dönen tek bir endpoint eklemek daha verimli olur.
                var blogResponse = await client.GetAsync("https://localhost:7060/api/Blogs/GetAllBlogsWithAuthorList");
                if (blogResponse.IsSuccessStatusCode)
                {
                    var blogJson = await blogResponse.Content.ReadAsStringAsync();
                    var blogs = JsonConvert.DeserializeObject<List<ResultAllBlogsWithAuthorDto>>(blogJson);
                    foreach (var item in values)
                    {
                        item.BlogCount = blogs.Count(x => x.categoryID == item.CategoryId);
                    }
                }
                return View(values);
            }
            return View();
        }
    }
}
