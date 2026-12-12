using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Interfaces;
using CarBook.Persistence.Context;

namespace CarBook.Persistence.Repositories
{
    // IRepository<T>'nin EF Core ile uygulanışı. _context.Set<T>() sayesinde her entity için
    // ayrı repository sınıfı yazmaya gerek kalmıyor.
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly CarBookContext _context;
        public Repository(CarBookContext context)
        {
            _context = context;
        }
        // Her metot kendi içinde SaveChangesAsync çağırıyor. Basit, ama birden fazla işlemi
        // tek transaction'da toplamak gerekirse Unit of Work eklenmeli.
        public async Task CreateAsync(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByFilterAsync(Expression<Func<T, bool>> filter)
        {
            // SingleOrDefault: filtreye birden fazla kayıt uyarsa exception fırlatır
            // (örn. aynı kullanıcı adı + şifreden iki kayıt varsa login hata verir).
            return await _context.Set<T>().SingleOrDefaultAsync(filter);
        }

        public async Task<T> GetByIdAsync(int id)
        {
            // FindAsync birincil anahtara göre arar; kayıt yoksa null döner.
            // Düzeltildi: Handler'lar null kontrolü yapmadığı için olmayan bir id istendiğinde
            // NullReferenceException (500) çıkıyordu. Artık burada anlamlı bir hata fırlatılıyor,
            // WebApi'deki ExceptionHandlingMiddleware de bunu 404'e çeviriyor.
            var value = await _context.Set<T>().FindAsync(id);
            if (value == null)
            {
                throw new KeyNotFoundException($"{typeof(T).Name} bulunamadı (id: {id}).");
            }
            return value;
        }

        public async Task RemoveAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
           _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}