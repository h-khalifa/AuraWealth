using AuraWealth.BuildingBlocks.Domain; // Adjust to your AggregateRoot / Entity base class
using AuraWealth.Identity.Domain.Users.Enums;
using AuraWealth.Identity.Domain.Users.Events;
using AuraWealth.Identity.Domain.Users.ValueObjects;

namespace AuraWealth.Identity.Domain.Users;

public sealed class User : AggregateRoot 
{
    private readonly List<RefreshToken> _refreshTokens = [];
    private readonly List<UserRole> _roles = [];

    public Email Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserStatus Status { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockedUntilUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? LastLoginAtUtc { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
    public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();

    private User() { } // EF Core

    private User(
        Guid id,
        Email email,
        string passwordHash,
        UserRole initialRole,
        DateTime utcNow)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Status = UserStatus.Active;
        CreatedAtUtc = utcNow;
        _roles.Add(initialRole);
    }

    public static User Register(
        Email email,
        string passwordHash,
        DateTime utcNow,
        UserRole initialRole = UserRole.Trader)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));

        var user = new User(Guid.NewGuid(), email, passwordHash, initialRole, utcNow);
        user.AddDomainEvent(new UserRegisteredDomainEvent(user.Id, user.Email.Value, utcNow));

        return user;
    }

    public bool CanAttemptLogin(DateTime utcNow)
    {
        if (Status == UserStatus.Suspended)
            return false;

        if (Status == UserStatus.Locked)
        {
            if (LockedUntilUtc.HasValue && utcNow < LockedUntilUtc.Value)
                return false;

            // Lockout window elapsed; allow attempt
            return true;
        }

        return true;
    }

    public void RecordSuccessfulLogin(DateTime utcNow)
    {
        if (Status == UserStatus.Suspended)
            throw new InvalidOperationException("Cannot log in to a suspended account.");

        Status = UserStatus.Active;
        FailedLoginAttempts = 0;
        LockedUntilUtc = null;
        LastLoginAtUtc = utcNow;
    }

    public void RecordFailedLogin(DateTime utcNow, int maxAttempts = 5, TimeSpan? lockoutDuration = null)
    {
        if (Status == UserStatus.Suspended)
            return;

        FailedLoginAttempts++;

        if (FailedLoginAttempts >= maxAttempts)
        {
            var duration = lockoutDuration ?? TimeSpan.FromMinutes(15);
            Status = UserStatus.Locked;
            LockedUntilUtc = utcNow.Add(duration);
            AddDomainEvent(new UserLockedOutDomainEvent(Id, LockedUntilUtc.Value));
        }
    }

    public RefreshToken IssueRefreshToken(string tokenHash, DateTime expiresAtUtc, DateTime utcNow)
    {
        if (Status == UserStatus.Suspended)
            throw new InvalidOperationException("Cannot issue a refresh token for a suspended account.");

        var token = new RefreshToken(Guid.NewGuid(), Id, tokenHash, expiresAtUtc, utcNow);
        _refreshTokens.Add(token);
        return token;
    }

    public RefreshToken RotateRefreshToken(
        string oldTokenHash,
        string newTokenHash,
        DateTime newExpiresAtUtc,
        DateTime utcNow)
    {
        if (Status == UserStatus.Suspended)
            throw new InvalidOperationException("Cannot refresh session for a suspended account.");

        var existingToken = _refreshTokens.FirstOrDefault(t => t.TokenHash == oldTokenHash)
            ?? throw new InvalidOperationException("Refresh token does not belong to this user.");

        // Token reuse detection: presenting an already-revoked token compromises the session family
        if (existingToken.IsRevoked)
        {
            RevokeAllRefreshTokens(utcNow);
            throw new InvalidOperationException("Refresh token has already been revoked. All active sessions have been terminated.");
        }

        if (existingToken.IsExpired(utcNow))
            throw new InvalidOperationException("Refresh token has expired.");

        existingToken.Revoke(utcNow, newTokenHash);

        var replacement = new RefreshToken(Guid.NewGuid(), Id, newTokenHash, newExpiresAtUtc, utcNow);
        _refreshTokens.Add(replacement);
        return replacement;
    }

    public void RevokeRefreshToken(string tokenHash, DateTime utcNow)
    {
        var token = _refreshTokens.FirstOrDefault(t => t.TokenHash == tokenHash);
        token?.Revoke(utcNow);
    }

    public void RevokeAllRefreshTokens(DateTime utcNow)
    {
        foreach (var token in _refreshTokens.Where(t => !t.IsRevoked))
        {
            token.Revoke(utcNow);
        }
    }

    public void ChangePassword(string newPasswordHash, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash cannot be empty.", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        RevokeAllRefreshTokens(utcNow);
    }

    public void AssignRole(UserRole role)
    {
        if (!_roles.Contains(role))
            _roles.Add(role);
    }

    public void Suspend(DateTime utcNow)
    {
        Status = UserStatus.Suspended;
        RevokeAllRefreshTokens(utcNow);
    }

    public void Activate()
    {
        Status = UserStatus.Active;
        FailedLoginAttempts = 0;
        LockedUntilUtc = null;
    }
}