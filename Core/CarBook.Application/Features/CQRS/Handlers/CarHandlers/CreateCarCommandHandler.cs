using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Features.CQRS.Commands.BrandCommands;
using CarBook.Application.Features.CQRS.Commands.CarCommands;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;

namespace CarBook.Application.Features.CQRS.Handlers.CarHandlers
{
    // Elle yazılmış CQRS: MediatR arayüzü yok, düz bir sınıf. Controller bu sınıfı doğrudan
    // enjekte edip Handle'ı çağırıyor (bkz. CarsController).
    // Command = veriyi değiştirir, geriye veri dönmez. Query = sadece okur.
    public class CreateCarCommandHandler
    {
        private readonly IRepository<Car> _repository;
        public CreateCarCommandHandler(IRepository<Car> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateCarCommand command)
        {
            // Command -> Entity eşlemesi elle yapılıyor. Entity'ye alan eklenince burayı da
            // güncellemek gerekiyor; AutoMapper bu tekrarı azaltabilir.
            await _repository.CreateAsync(new Car
            {
                BigImageUrl = command.BigImageUrl,
                Luggage = command.Luggage,
                Km = command.Km,
                Model = command.Model,
                Seat = command.Seat,
                Transmission = command.Transmission,
                CoverImageUrl = command.CoverImageUrl,
                BrandID = command.BrandID,
                Fuel = command.Fuel
            });
        }
    }
}
