using System;
using System.Text.RegularExpressions;
using DoorDashIntegration.Shared.Extensions;

namespace DoorDashIntegration.Shared.ApplicationResponseModel
{
    public class ApplicationError
    {
        public FailureCategory Category { get; }
        public string Type { get; }
        public string Message { get; }
        public Exception? Trace { get; }
        public bool ShouldLog { get; }
        public ApplicationError(FailureCategory category, string type, string message, Exception? trace = null, bool shouldLog = true)
        {
            Ensure.IsNotDefault(category, nameof(category));
            Ensure.That(type, s => 
                string.IsNullOrEmpty(s) ||
                Regex.IsMatch(s, "[A-Za-z_]"), "Failure type must be alpha snake cased.");

            Category = category;
            Type = type?.ToLower() ?? Category.GetDescription();
            Message = message;
            Trace = trace;
            ShouldLog = shouldLog;
        }
    }
}
