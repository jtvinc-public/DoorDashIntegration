using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DoorDashIntegration.Shared.ApplicationResponseModel;
using DoorDashIntegration.Shared.ServiceResponseModel;

namespace DoorDashIntegration.Func
{
    public abstract class BaseCallback(ILogger logger)
    {
        protected ILogger Logger { get; } = logger;

        protected IActionResult ConstructResponse<TSource, TDestination>(ObjectResponse<TSource> result, Func<TSource, TDestination> map)
            where TDestination : class
        {
            IActionResult response;
            var mapped = result.Result != null ? map(result.Result.Value) : null;

            switch (result.ResultType)
            {
                case ApplicationResult.Created:
                case ApplicationResult.Updated:
                case ApplicationResult.Ok:
                    response = mapped == null
                        ? (IActionResult) new OkResult()
                        : new StatusCodeObjectResult(StatusCodes.Status200OK, new ViewModelResult<TDestination>(mapped));
                    break;
                case ApplicationResult.Deleted:
                case ApplicationResult.NoOp:
                case ApplicationResult.NotFound:
                    response = new OkResult();
                    break;
                case ApplicationResult.Faulted:
                    response = new OkObjectResult(ConstructError(result.Error!));
                    break;
                default:
                    var msg = $"Unknown ResultType: {result.ResultType}.";
                    Logger.LogCritical(msg);
                    response = new OkObjectResult(msg);
                    break;
            }

            return response;
        }

        protected IActionResult ConstructError(ApplicationError error)
        {
            var standardError = new StandardServiceError
            {
                Errors = [new ServiceErrorEntry { Key = error.Type, Message = error.Message }]
            };

            if(error.ShouldLog)
                Logger.LogCritical(error.Trace, "{type}: {error}", error.Type, error.Message);

            IActionResult result;

            switch (error.Category)
            {
                case FailureCategory.Unspecified:
                    standardError.Code = StatusCodes.Status500InternalServerError;
                    standardError.Errors.Add(new ServiceErrorEntry { Key = "category_not_set", Message = "The failure category was not set on the application result."});
                    result = new StatusCodeObjectResult(standardError.Code, error);
                    break;
                case FailureCategory.ServerError:
                    standardError.Code = StatusCodes.Status500InternalServerError;
                    result = new StatusCodeObjectResult(standardError.Code, standardError);
                    break;
                case FailureCategory.InfrastructureError:
                    standardError.Code = StatusCodes.Status502BadGateway;
                    result = new StatusCodeObjectResult(standardError.Code, standardError);
                    break;
                case FailureCategory.ClientInputError:
                    standardError.Code = StatusCodes.Status400BadRequest;
                    result = new StatusCodeObjectResult(standardError.Code, standardError);
                    break;
                default:
                    standardError.Code = StatusCodes.Status500InternalServerError;
                    standardError.Errors.Add(new ServiceErrorEntry { Key = "unknown_category", Message = $"There is no handling case for '{error.Category}'." });
                    result = new StatusCodeObjectResult(standardError.Code, error);
                    break;
            }

            return result;
        }

        public class StatusCodeObjectResult : ObjectResult
        {
            public StatusCodeObjectResult(int statusCode, object value) : base(value) => StatusCode = statusCode;
        }

    }
}
