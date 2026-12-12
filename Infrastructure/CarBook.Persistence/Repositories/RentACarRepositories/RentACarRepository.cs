using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Interfaces.RentACarInterfaces;
using CarBook.Domain.Entities;
using CarBook.Persistence.Context;

namespace CarBook.Persistence.Repositories.RentACarRepositories
{
    public class RentACarRepository : IRentACarRepository
    {
        private readonly CarBookContext _context;
        public RentACarRepository(CarBookContext context)
        {
            _context = context;
        }
        public async Task<List<RentACar>> GetByFilterAsync(Expression<Func<RentACar, bool>> filter)
        {
            // ThenInclude ile Car -> Brand zinciri de çekiliyor, çünkü handler'da y.Car.Brand.Name okunuyor.
            // Fiyatlar da yükleniyor: liste sayfasında günlük fiyat "000" diye sabit yazılıydı.
            var values = await _context.RentACars.Where(filter)
                .Include(x => x.Car).ThenInclude(y => y.Brand)
                .Include(x => x.Car).ThenInclude(y => y.CarPricings).ThenInclude(z => z.Pricing)
                .ToListAsync();
            return values;
        }
    }
}
//var values = _context.CarPricings.Include(x => x.Car).ThenInclude(y => y.Brand).Include(x => x.Pricing).Where(z => z.PricingID == 2).ToList();