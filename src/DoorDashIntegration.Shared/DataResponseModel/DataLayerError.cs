using System;
using static System.Text.RegularExpressions.Regex;

namespace DoorDashIntegration.Shared.DataResponseModel
{
    public class DataLayerError
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public Exception? Exception { get; set; }
        public DataLayerError(string type, string message, Exception? exception = null)
        {
            Ensure.That(type, s =>
                string.IsNullOrEmpty(s) ||
                IsMatch(s, "[A-Za-z_]"), "Failure type must be alpha snake cased.");

            Type = type;
            Message = Ensure.IsNotNullOrEmpty(message, nameof(message));
            Exception = exception;
        }
    }
}