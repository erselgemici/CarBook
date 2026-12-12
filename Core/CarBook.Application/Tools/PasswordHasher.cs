using System;
using System.Security.Cryptography;

namespace CarBook.Application.Tools
{
    // Şifreler veritabanında düz metin duruyordu; artık PBKDF2 (SHA256) ile hash'leniyor.
    // Saklanan biçim: PBKDF2$iterasyon$salt$hash  (salt ve hash Base64)
    // Ek paket gerekmesin diye .NET'in kendi sınıfları kullanıldı.
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            // Her şifre için rastgele salt: aynı şifreyi kullanan iki kişinin hash'i farklı çıkar.
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool IsHashed(string storedPassword)
        {
            return storedPassword != null && storedPassword.StartsWith(Prefix + "$");
        }

        public static bool Verify(string password, string storedPassword)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedPassword))
            {
                return false;
            }

            // Eski kayıtlar (ve örnek veri betiği) düz metin; onlar birebir karşılaştırılıyor.
            // Giriş başarılı olunca handler şifreyi hash'leyip güncelliyor.
            if (!IsHashed(storedPassword))
            {
                return password == storedPassword;
            }

            string[] parts = storedPassword.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations))
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            // FixedTimeEquals: karşılaştırma süresinden bilgi sızmasın diye.
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
