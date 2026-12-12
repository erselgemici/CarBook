using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Enums;
using CarBook.Application.Exceptions;
using CarBook.Application.Tools;
using CarBook.Application.Features.Mediator.Commands.AppUserCommands;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;

namespace CarBook.Application.Features.Mediator.Handlers.AppUserHandlers
{
    public class CreateAppUserCommandHandler : IRequestHandler<CreateAppUserCommand>
    {
        private readonly IRepository<AppUser> _repository;
        public CreateAppUserCommandHandler(IRepository<AppUser> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateAppUserCommand request, CancellationToken cancellationToken)
        {
            // Düzeltildi: Aynı kullanıcı adıyla ikinci kayıt açılabiliyordu; girişte SingleOrDefault
            // iki kayıt bulunca hata veriyordu. Artık kayıt öncesi kontrol ediliyor.
            var existingUser = await _repository.GetByFilterAsync(x => x.Username == request.Username);
            if (existingUser != null)
            {
                throw new BusinessException("Bu kullanıcı adı zaten kullanılıyor.");
            }

            await _repository.CreateAsync(new AppUser
            {
                // Düzeltildi: Şifre artık düz metin değil, hash'lenerek kaydediliyor (bkz. PasswordHasher).
                Password = PasswordHasher.Hash(request.Password),
                Username = request.Username,
                // Yeni kayıt olan herkes Member rolüyle başlıyor.
                AppRoleId = (int)RolesType.Member,
                Email = request.Email,
                Name = request.Name,
                Surname = request.Surname
            });
        }
    }
}
