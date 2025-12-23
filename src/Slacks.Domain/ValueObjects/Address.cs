using Slacks.Domain.Common;

namespace Slacks.Domain.ValueObjects
{
    public sealed class Address
    {
        public string Line1 { get; }
        public string? Line2 { get; }
        public string City { get; }
        public string State { get; }
        public string PostalCode { get; }
        public string Country { get; }

        private Address(string line1, string? line2, string city, string state, string postalCode, string country)
        {
            Line1 = line1;
            Line2 = line2;
            City = city;
            State = state;
            PostalCode = postalCode;
            Country = country;
        }

        public static Result<Address> Create(string line1, string? line2, string city, string state, string postalCode, string country)
        {
            if (string.IsNullOrWhiteSpace(line1)) return Result<Address>.Failure("Line1 is required");
            if (string.IsNullOrWhiteSpace(city)) return Result<Address>.Failure("City is required");
            if (string.IsNullOrWhiteSpace(state)) return Result<Address>.Failure("State is required");
            if (string.IsNullOrWhiteSpace(postalCode)) return Result<Address>.Failure("PostalCode is required");
            if (string.IsNullOrWhiteSpace(country)) return Result<Address>.Failure("Country is required");

            return Result<Address>.Success(new Address(line1.Trim(), line2?.Trim(), city.Trim(), state.Trim(), postalCode.Trim(), country.Trim()));
        }
    }
}
