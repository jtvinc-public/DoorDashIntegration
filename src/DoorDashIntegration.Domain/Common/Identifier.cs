using DoorDashIntegration.Shared;

namespace DoorDashIntegration.Domain.Common
{
    public class Identifier : ValueObject<Identifier>
    {
        public string Value { get; }

        protected Identifier(string? value)
        {
            Value = Ensure.IsNotNullOrEmpty(value, nameof(value));
        }

        public static implicit operator Identifier(string? value) => new Identifier(value);
        public static implicit operator string(Identifier value) => value.Value;

        public override string ToString() => Value;
    }
}