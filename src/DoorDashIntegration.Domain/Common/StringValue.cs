namespace DoorDashIntegration.Domain.Common
{
    public sealed class StringValue(string value) : ValueObject<StringValue>
    {

        public string Value { get; } = value;

        public static implicit operator string(StringValue value) => value.Value;
        public static implicit operator StringValue(string value) => new StringValue(value);

        public override string ToString() => Value;
    }
}