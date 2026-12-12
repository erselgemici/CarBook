using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Dtos;
using CarBook.Application.Features.Mediator.Results.AppUserResults;

namespace CarBook.Application.Tools
{
    public class JwtTokenGenerator
    {
        public static TokenResponseDto GenerateToken(GetCheckAppUserQueryResult result)
        {
            // Claim = token'ın içine yazılan bilgi. Role claim'i [Authorize(Roles = ...)] kontrolünde,
            // NameIdentifier ise kullanıcının id'sini taşımak için kullanılıyor.
            var claims = new List<Claim>();

            if(!string.IsNullOrWhiteSpace(result.Role))
            claims.Add(new Claim(ClaimTypes.Role, result.Role));

            claims.Add(new Claim(ClaimTypes.NameIdentifier,result.Id.ToString()));

            if (!string.IsNullOrWhiteSpace(result.Username))
                claims.Add(new Claim("Username",result.Username));

            // Simetrik imza (HmacSha256): token'ı imzalayan ve doğrulayan taraf aynı Key'i kullanıyor.
            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTokenDefaults.Key));

            var signinCredentials=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var expireDate = DateTime.UtcNow.AddDays(JwtTokenDefaults.Expire);

            JwtSecurityToken token = new JwtSecurityToken(issuer: JwtTokenDefaults.ValidIssuer, audience: JwtTokenDefaults.ValidAudience, claims: claims, notBefore: DateTime.UtcNow, expires: expireDate, signingCredentials: signinCredentials);

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            // Dönen şey token metni + bitiş tarihi. WebUI bu tarihi cookie'nin süresi olarak kullanıyor.
            return new TokenResponseDto(tokenHandler.WriteToken(token), expireDate);
        }
    }
}
