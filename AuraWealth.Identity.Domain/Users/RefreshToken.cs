using AuraWealth.BuildingBlocks.Domain;

namespace AuraWealth.Identity.Domain.Users
{
    public sealed class RefreshToken : Entity
    {
        public Guid UserId { get; private set; }
        public string TokenHash { get; private set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? RevokedAtUtc { get; private set; }
        public string? ReplacedByTokenHash { get; private set; }

        private RefreshToken() { } // EF Core

        internal RefreshToken(
            Guid id,
            Guid userId,
            string tokenHash,
            DateTime expiresAtUtc,
            DateTime createdAtUtc)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
                throw new ArgumentException("Token hash cannot be empty.", nameof(tokenHash));

            if (expiresAtUtc <= createdAtUtc)
                throw new ArgumentException("Expiration must be after creation time.", nameof(expiresAtUtc));

            Id = id;
            UserId = userId;
            TokenHash = tokenHash;
            ExpiresAtUtc = expiresAtUtc;
            CreatedAtUtc = createdAtUtc;
        }

        public bool IsRevoked => RevokedAtUtc.HasValue;
        public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;
        public bool IsActive(DateTime utcNow) => !IsRevoked && !IsExpired(utcNow);

        internal void Revoke(DateTime utcNow, string? replacedByTokenHash = null)
        {
            if (IsRevoked)
                return;

            RevokedAtUtc = utcNow;
            ReplacedByTokenHash = replacedByTokenHash;
        }
    }
}
