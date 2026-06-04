using System.Security.Cryptography;
using System.Text;
using Rentix.Seguridad.Business.Interfaces;

namespace Rentix.Seguridad.Business.Services;

public class PasswordHasherService : IPasswordHasherService
{
    private const int SaltSizeBytes = 16;
    private const int KeySizeBytes = 32;
    private const int Iterations = 100_000;

    public PasswordHashResult HashPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        var salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        var hash = HashInternal(password, salt);
        return new PasswordHashResult(Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public PasswordVerificationResult VerifyPassword(string password, string storedHash, string storedSalt)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(storedHash);
        ArgumentNullException.ThrowIfNull(storedSalt);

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

    private static byte[] HashInternal(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(
            password: Encoding.UTF8.GetBytes(password),
            salt: salt,
            iterations: Iterations,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: KeySizeBytes);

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
