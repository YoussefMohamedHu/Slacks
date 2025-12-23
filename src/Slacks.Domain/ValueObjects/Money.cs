using System;
using Slacks.Domain.Common;
using Slacks.Domain.Enums;

namespace Slacks.Domain.ValueObjects
{
    public sealed class Money : IEquatable<Money>
    {
        public decimal Amount { get; }
        public Currency Currency { get; }

        private Money(decimal amount, Currency currency)
        {
            Amount = amount;
            Currency = currency;
        }

        public static Result<Money> Create(decimal amount, Currency currency)
        {
            if (amount < 0)
            {
                return Result<Money>.Failure("Amount cannot be negative");
            }

            return Result<Money>.Success(new Money(amount, currency));
        }

        public static Money Zero(Currency currency) => new Money(0, currency);

        public Money Add(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount - other.Amount, Currency);
        }

        public Money Multiply(decimal multiplier)
        {
            return new Money(Amount * multiplier, Currency);
        }

        private void EnsureSameCurrency(Money other)
        {
            if (Currency != other.Currency)
            {
                throw new InvalidOperationException("Cannot operate on different currencies");
            }
        }

        public bool Equals(Money? other)
        {
            if (other is null) return false;
            return Amount == other.Amount && Currency == other.Currency;
        }

        public override bool Equals(object? obj) => Equals(obj as Money);

        public override int GetHashCode() => HashCode.Combine(Amount, Currency);

        public override string ToString() => $"{Amount:N2} {Currency}";

        public static bool operator >(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return left.Amount > right.Amount;
        }

        public static bool operator <(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return left.Amount < right.Amount;
        }
    }
}
