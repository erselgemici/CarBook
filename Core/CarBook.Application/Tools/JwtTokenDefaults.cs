using Microsoft.Extensions.Configuration;
using System;

namespace CarBook.Application.Tools
{
    // Düzeltildi: Bu değerler (gizli anahtar dahil) kodun içinde sabit (const) duruyordu ve repoya gidiyordu.
    // Artık uygulama açılırken yapılandırmadan okunuyor (Program.cs -> JwtTokenDefaults.Load):
    //   - Issuer, Audience, süre : appsettings.json > JwtSettings (gizli değil)
    //   - Key                    : User Secrets (JwtSettings:Key) ya da JwtSettings__Key ortam değişkeni
    // Kullanan yerler (JwtTokenGenerator, Program.cs) değişmedi; hâlâ JwtTokenDefaults.Key diye okuyor.
    public class JwtTokenDefaults
    {
        public static string ValidAudience { get; private set; }
        public static string ValidIssuer { get; private set; }
        public static string Key { get; private set; }
        // Birimi gün: JwtTokenGenerator'da AddDays(Expire) ile kullanılıyor.
        public static int Expire { get; private set; }

        public static void Load(IConfiguration configuration)
        {
            var section = configuration.GetSection("JwtSettings");
            ValidAudience = section["ValidAudience"];
            ValidIssuer = section["ValidIssuer"];
            Expire = int.TryParse(section["ExpireDays"], out int days) ? days : 5;
            Key = section["Key"];

            // Anahtar yoksa uygulama hiç açılmasın; yoksa hata ilk giriş denemesinde anlaşılmaz bir şekilde çıkar.
            // HmacSha256 için anahtar en az 256 bit (32 karakter) olmalı.
            if (string.IsNullOrWhiteSpace(Key) || Key.Length < 32)
            {
                throw new InvalidOperationException(
                    "JWT anahtarı bulunamadı ya da 32 karakterden kısa. CarBook.WebApi projesi için User Secrets'a " +
                    "'JwtSettings:Key' değerini ekleyin (kurulum adımları README.md dosyasında).");
            }
        }
    }
}
