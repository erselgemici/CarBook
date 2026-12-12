using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Features.Mediator.Queries.AppUserQueries;
using CarBook.Application.Features.Mediator.Results.AppUserResults;
using CarBook.Application.Interfaces;
using CarBook.Application.Tools;
using CarBook.Domain.Entities;

namespace CarBook.Application.Features.Mediator.Handlers.AppUserHandlers
{
    public class GetCheckAppUserQueryHandler : IRequestHandler<GetCheckAppUserQuery, GetCheckAppUserQueryResult>
    {
        private readonly IRepository<AppUser> _appUserRepository;
        private readonly IRepository<AppRole> _appRoleRepository;

        public GetCheckAppUserQueryHandler(IRepository<AppUser> appUserRepository, IRepository<AppRole> appRoleRepository)
        {
            _appUserRepository = appUserRepository;
            _appRoleRepository = appRoleRepository;
        }

        public async Task<GetCheckAppUserQueryResult> Handle(GetCheckAppUserQuery request, CancellationToken cancellationToken)
        {
            var values = new GetCheckAppUserQueryResult();
            // Login kontrolü: önce kullanıcı adıyla kayıt bulunuyor, şifre sonra PasswordHasher ile doğrulanıyor.
            // (Hash'li şifre SQL tarafında karşılaştırılamaz; her kayıtta salt farklı.)
            var user = await _appUserRepository.GetByFilterAsync(x => x.Username == request.Username);
            if (user == null || !PasswordHasher.Verify(request.Password, user.Password))
            {
                values.IsExist = false;
            }
            else
            {
                // Eski düz metin şifreyle giriş yapıldıysa şifre bu noktada hash'lenip kaydediliyor;
                // böylece mevcut kullanıcılar için ayrıca bir dönüştürme betiği gerekmiyor.
                if (!PasswordHasher.IsHashed(user.Password))
                {
                    user.Password = PasswordHasher.Hash(request.Password);
                    await _appUserRepository.UpdateAsync(user);
                }

                values.IsExist = true;
                values.Username = user.Username;
                // Rol adı ayrı bir sorguyla alınıyor; bu ad token'a Role claim'i olarak yazılacak.
                values.Role = (await _appRoleRepository.GetByFilterAsync(x => x.AppRoleId == user.AppRoleId)).AppRoleName;
                values.Id = user.AppUserId;
            }
            return values;
        }
    }
}
