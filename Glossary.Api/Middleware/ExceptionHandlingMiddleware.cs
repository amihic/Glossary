using System.Net;
using System.Text.Json;
using Glossary.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Glossary.Application.Exceptions;

namespace Glossary.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception occurred.");

            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {

        var (statusCode, title) = exception switch
        {
            ForbiddenAccessException => (HttpStatusCode.Forbidden, "Forbidden"),

            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized"),

            KeyNotFoundException => (HttpStatusCode.NotFound, "Resource not found"),

            ValidationException => (HttpStatusCode.BadRequest, "Validation failed"),

            DomainException => (HttpStatusCode.BadRequest, "Business rule violation"),

            InvalidOperationException => (HttpStatusCode.Conflict, "Operation conflict"),

            _ => (HttpStatusCode.InternalServerError, "Server error")
        };


        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = exception is ValidationException
                ? "One or more validation errors occurred."
                : statusCode == HttpStatusCode.InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message,
            Instance = context.Request.Path
        };

        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            problemDetails.Extensions["errors"] = errors;
        }

        await context.Response.WriteAsJsonAsync(
            problemDetails,
            options: (JsonSerializerOptions?)null,
            contentType: "application/problem+json");
    }
}
