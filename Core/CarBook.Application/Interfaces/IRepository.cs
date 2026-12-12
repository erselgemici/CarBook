using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Interfaces
{
    // Onion mimarinin kilit noktası: arayüz burada (Application), uygulaması Persistence'ta (Repository<T>).
    // Bağımlılık yönü içe doğru: Persistence -> Application -> Domain.
    // Application projesi EF Core'u hiç referans almıyor.
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        // Kayıt yoksa KeyNotFoundException fırlatır (null dönmez); API bunu 404 olarak döner.
        Task<T> GetByIdAsync(int id);
        Task CreateAsync(T  entity);
        Task UpdateAsync(T entity);
        Task RemoveAsync(T entity);
        // Func değil Expression: EF Core lambda'yı SQL'e çevirebilsin diye.
        // Login'deki kullanıcı adı + şifre kontrolü bu metotla yapılıyor.
        Task<T?> GetByFilterAsync(Expression<Func<T, bool>> filter);
    }
}
