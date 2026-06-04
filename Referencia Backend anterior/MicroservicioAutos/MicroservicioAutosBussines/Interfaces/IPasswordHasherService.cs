namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IPasswordHasherService
    {
        PasswordHashResult HashPassword(string password);

        PasswordVerificationResult VerifyPassword(string password, string storedHash, string storedSalt);
    }

    public sealed record PasswordHashResult(string PasswordHash, string PasswordSalt);

    public sealed record PasswordVerificationResult(bool Verified, bool NeedsUpgrade, PasswordHashResult? UpgradedHash);
}

