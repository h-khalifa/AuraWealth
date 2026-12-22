using System.Net.Mail;

namespace AuraWealth.Identity.Domain.Users.ValueObjects
{
    public sealed record Email
    {
        public const int MaxLength = 256;

        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email address cannot be empty.", nameof(value));

            var normalized = value.Trim().ToLowerInvariant();

            if (normalized.Length > MaxLength)
                throw new ArgumentException($"Email address cannot exceed {MaxLength} characters.", nameof(value));

            try
            {
                var address = new MailAddress(normalized);
                if (!string.Equals(address.Address, normalized, StringComparison.Ordinal))
                    throw new ArgumentException("Email address format is invalid.", nameof(value));
            }
            catch (FormatException ex)
            {
                throw new ArgumentException("Email address format is invalid.", nameof(value), ex);
            }

            return new Email(normalized);
        }

        public override string ToString() => Value;
    }
}
