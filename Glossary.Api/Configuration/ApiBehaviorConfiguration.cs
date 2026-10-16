using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Glossary.Api.Configuration;

public static class ApiBehaviorConfiguration
{
    public static void Configure(ApiBehaviorOptions options)
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var jsonError = context.ModelState
                .SelectMany(entry => entry.Value!.Errors)
                .FirstOrDefault(error =>
                    FindJsonException(error.Exception) is not null ||
                    error.ErrorMessage.Contains(
                        "could not be converted",
                        StringComparison.OrdinalIgnoreCase));

            if (jsonError is not null)
            {
                var exception = FindJsonException(jsonError.Exception);

                var path = exception?.Path;

                if (string.IsNullOrWhiteSpace(path))
                {
                    path = context.ModelState
                        .FirstOrDefault(entry =>
                            entry.Value!.Errors.Contains(jsonError))
                        .Key;
                }

                var field = path?.StartsWith("$.") == true
                    ? path[2..]
                    : path ?? "request";

                var details = new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        [field] =
                        [
                            $"Invalid value or format for field '{field}'."
                        ]
                    })
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid request format."
                };

                return new BadRequestObjectResult(details);
            }

            return new BadRequestObjectResult(
                new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Request validation failed."
                });
        };
    }

    private static JsonException? FindJsonException(Exception? exception)
    {
        while (exception is not null)
        {
            if (exception is JsonException jsonException)
                return jsonException;

            exception = exception.InnerException;
        }

        return null;
    }
}