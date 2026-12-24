using System.Diagnostics;
using CRM.Medical.API.ExceptionHandlers;
using CRM.Medical.API.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.WebUtilities;

namespace CRM.Medical.API.Extensions;

/// <summary>One error format for exceptions, invalid input and empty 4xx/5xx responses.</summary>
public static class ApiErrorExtensions
{
    public static IServiceCollection AddApiErrors(this IServiceCollection services, IHostEnvironment environment)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Instance ??= ctx.HttpContext.Request.Path.Value;
                ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
                if (Activity.Current?.Id is { } activityId)
                    ctx.ProblemDetails.Extensions["traceParent"] = activityId;

                if (environment.IsDevelopment() && ctx.Exception is not null)
                    ctx.ProblemDetails.Extensions["exceptionType"] = ctx.Exception.GetType().FullName!;
            };
        });

        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = context =>
                new BadRequestObjectResult(ApiEnvelope.ValidationFailed(DescribeErrors(context.ModelState))));
        return services;
    }

    /// <summary>Gives a body to error responses that have none, such as an unknown route.</summary>
    public static IApplicationBuilder UseApiStatusCodePages(this IApplicationBuilder app) =>
        app.UseStatusCodePages(async statusCodeContext =>
        {
            var httpContext = statusCodeContext.HttpContext;
            var statusCode = httpContext.Response.StatusCode;
            var title = ReasonPhrases.GetReasonPhrase(statusCode);
            await httpContext.Response.WriteAsJsonAsync(
                ApiEnvelope.FromHttpStatusCode(statusCode, string.IsNullOrEmpty(title) ? null : title),
                httpContext.RequestAborted);
        });

    private static List<string> DescribeErrors(ModelStateDictionary modelState)
    {
        var errors = new List<string>();
        foreach (var (key, entry) in modelState)
        {
            var prefix = string.IsNullOrEmpty(key) ? "Field" : key;
            foreach (var error in entry.Errors)
            {
                if (string.IsNullOrEmpty(error.ErrorMessage))
                    errors.Add(prefix + " is invalid.");
                else if (error.ErrorMessage.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    errors.Add(error.ErrorMessage);
                else
                    errors.Add($"{prefix}: {error.ErrorMessage}");
            }
        }

        if (errors.Count == 0)
            errors.Add("The request was invalid or could not be read.");
        return errors;
    }
}
