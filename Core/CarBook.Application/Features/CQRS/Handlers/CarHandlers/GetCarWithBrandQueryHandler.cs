using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Constants;
using CarBook.Application.Features.CQRS.Results.CarResults;
using CarBook.Application.Interfaces;
using CarBook.Application.Interfaces.CarInterfaces;
using CarBook.Domain.Entities;

namespace CarBook.Application.Features.CQRS.Handlers.CarHandlers
{
    public class GetCarWithBrandQueryHandler
    {
        // Genel IRepository<Car> yerine ICarRepository: marka adı için Include gerekiyor.
        private readonly ICarRepository _repository;

        public GetCarWithBrandQueryHandler(ICarRepository repository)
        {
            _repository = repository;
        }
        // Bu handler senkron (Task dönmüyor); diğerleriyle tutarlı olması için async yapılabilir.
        public List<GetCarWithBrandQueryResult> Handle()
        {
            var values = _repository.GetCarsListWithBrands();
            return values.Select(x => new GetCarWithBrandQueryResult
            {
                BrandName = x.Brand.Name,
                BrandID = x.BrandID,
                BigImageUrl = x.BigImageUrl,
                CarID = x.CarID,
                CoverImageUrl = x.CoverImageUrl,
                Fuel = x.Fuel,
                Km = x.Km,
                Luggage = x.Luggage,
                Model = x.Model,
                Seat = x.Seat,
                Transmission = x.Transmission,
                // Ana sayfadaki araç kartlarında fiyat sabit "1200₺" yazıyordu; artık aracın günlük fiyatı dönüyor.
                DailyAmount = x.CarPricings.Where(y => y.Pricing.Name == PricingNames.Daily).Select(y => y.Amount).FirstOrDefault()
            }).ToList();
        }
    }
}
