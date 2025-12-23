using System.Text.RegularExpressions;
using Slacks.Domain.Common;

namespace Slacks.Domain.ValueObjects
{
    public sealed class Email
    {
        private static readonly Regex EmailRegex = new(
            "^[^\\s@]+@[^\\s@]+\\.[^\\s@]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        public static Result<Email> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Result<Email>.Failure("Email is required");
            var trimmed = value.Trim();
            if (!EmailRegex.IsMatch(trimmed)) return Result<Email>.Failure("Email format is invalid");
            return Result<Email>.Success(new Email(trimmed.ToLowerInvariant()));
        }

        public override string ToString() => Value;
    }
}
