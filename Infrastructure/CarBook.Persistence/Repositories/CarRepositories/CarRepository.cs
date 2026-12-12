using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Interfaces.CarInterfaces;
using CarBook.Domain.Entities;
using CarBook.Persistence.Context;

namespace CarBook.Persistence.Repositories.CarRepositories
{
    public class CarRepository : ICarRepository
    {
        private readonly CarBookContext _context;
        public CarRepository(CarBookContext context)
        {
            _context = context;
        }

        public int GetCarCount()
        {
            var value = _context.Cars.Count();
            return value;
        }

        // Include = Brand tablosuyla join. Include olmazsa x.Brand null gelir ve handler'daki
        // x.Brand.Name satırı NullReferenceException verir. Genel Repository<T> Include yapamadığı
        // için bu özel repository yazıldı.
        public List<Car> GetCarsListWithBrands()
        {
            // Günlük fiyatı da dönebilmek için fiyat bilgileri (CarPricings -> Pricing) birlikte yükleniyor.
            var values = _context.Cars.Include(x => x.Brand).Include(x => x.CarPricings).ThenInclude(y => y.Pricing).ToList();
            return values;
        }
        public List<Car> GetLast5CarsWithBrands()
        {
            var values = _context.Cars.Include(x => x.Brand).Include(x => x.CarPricings).ThenInclude(y => y.Pricing).OrderByDescending(x => x.CarID).Take(5).ToList();
            return values;
        }
    }
}
