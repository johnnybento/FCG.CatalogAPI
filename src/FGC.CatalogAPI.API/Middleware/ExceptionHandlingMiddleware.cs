using System.Net;
using System.Text.Json;
using FluentValidation;
using FGC.CatalogAPI.Domain.Exceptions;

namespace FGC.CatalogAPI.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await WriteJson(context, (int)HttpStatusCode.BadRequest, new
            {
                error = "Validation failed",
                details = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            });
        }
        catch (DomainException ex)
        {
            await WriteJson(context, (int)HttpStatusCode.BadRequest, new { error = ex.Message });
        }
    }

    private static async Task WriteJson(HttpContext context, int statusCode, object body)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(body));
    }
}
