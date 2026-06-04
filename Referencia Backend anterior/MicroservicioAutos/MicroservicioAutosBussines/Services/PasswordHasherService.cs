using System;
using System.Security.Cryptography;
using System.Text;
using MicroservicioAutosBusiness.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class PasswordHasherService : IPasswordHasherService
    {
        // Académico pero sólido: PBKDF2(SHA256) con salt aleatorio.
        // Si se requiere endurecer más, subir iteraciones y/o tamaño de hash.
        private const int SaltSizeBytes = 16;
        private const int KeySizeBytes = 32;
        private const int Iterations = 100_000;

        public PasswordHashResult HashPassword(string password)
        {
            if (password is null) throw new ArgumentNullException(nameof(password));

            var salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
            var hash = HashInternal(password, salt);

            return new PasswordHashResult(
                PasswordHash: Convert.ToBase64String(hash),
                PasswordSalt: Convert.ToBase64String(salt));
        }

        public PasswordVerificationResult VerifyPassword(string password, string storedHash, string storedSalt)
        {
            if (password is null) throw new ArgumentNullException(nameof(password));
            if (storedHash is null) throw new ArgumentNullException(nameof(storedHash));
            if (storedSalt is null) throw new ArgumentNullException(nameof(storedSalt));

            // Compatibilidad controlada: si no hay salt (legacy), comparamos texto plano.
            // Si valida, se propone upgrade inmediato a PBKDF2.
            if (string.IsNullOrWhiteSpace(storedSalt))
            {
                var legacyOk = FixedTimeEqualsUtf8(storedHash, password);
                if (!legacyOk) return new PasswordVerificationResult(false, false, null);

                var upgraded = HashPassword(password);
                return new PasswordVerificationResult(true, true, upgraded);
            }

            if (!TryFromBase64(storedSalt, out var saltBytes) || !TryFromBase64(storedHash, out var hashBytes))
            {
                var legacyOk = FixedTimeEqualsUtf8(storedHash, password);
                if (!legacyOk) return new PasswordVerificationResult(false, false, null);

                var upgraded = HashPassword(password);
                return new PasswordVerificationResult(true, true, upgraded);
            }

            var computed = HashInternal(password, saltBytes);
            var ok = CryptographicOperations.FixedTimeEquals(computed, hashBytes);
            return new PasswordVerificationResult(ok, false, null);
        }

        private static byte[] HashInternal(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(password),
                salt: salt,
                iterations: Iterations,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: KeySizeBytes);
        }

        private static bool TryFromBase64(string value, out byte[] bytes)
        {
            try
            {
                bytes = Convert.FromBase64String(value);
                return true;
            }
            catch
            {
                bytes = Array.Empty<byte>();
                return false;
            }
        }

        private static bool FixedTimeEqualsUtf8(string left, string right)
        {
            var a = Encoding.UTF8.GetBytes(left);
            var b = Encoding.UTF8.GetBytes(right);
            return CryptographicOperations.FixedTimeEquals(a, b);
        }
    }
}

