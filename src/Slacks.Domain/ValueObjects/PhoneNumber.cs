using System.Text.RegularExpressions;
using Slacks.Domain.Common;

namespace Slacks.Domain.ValueObjects
{
    public sealed class PhoneNumber
    {
        private static readonly Regex DigitsOnly = new("^[0-9]{7,15}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public string Value { get; }

        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static Result<PhoneNumber> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Result<PhoneNumber>.Failure("Phone number is required");
            var digits = Regex.Replace(value, "[^0-9]", string.Empty);
            if (!DigitsOnly.IsMatch(digits)) return Result<PhoneNumber>.Failure("Phone number must be 7-15 digits");
            return Result<PhoneNumber>.Success(new PhoneNumber(digits));
        }

        public override string ToString() => Value;
    }
}
