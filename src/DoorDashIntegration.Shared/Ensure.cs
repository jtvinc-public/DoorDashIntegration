using System;

namespace DoorDashIntegration.Shared
{
    public static class Ensure
    {
        public static string IsNotNullOrEmpty(string? value, string parameterName)
        {
            return string.IsNullOrEmpty(value) ? throw new ArgumentException($"{parameterName} cannot be null!", parameterName) : value;
        }
        public static T IsNotNull<T>(T value, string parameterName)
        {
            return value ?? throw new ArgumentNullException(parameterName);
        }
        public static T IsNotDefault<T>(T value, string paramName)
        {
            if (!Equals(value, default(T)))
                return value;

            var message = $"Value must be {default(T)}: {value}.";
            throw new ArgumentException(message, paramName);
        }
        public static T That<T>(T value, Func<T, bool> predicate, string message)
        {
            return !predicate(value) ? throw new ArgumentException(message) : value;
        }
    }
}
