using FluentValidation;
using Microsoft.AspNetCore.Http;
using Serilog;
using Shared.Application.Interfaces;
using Shared.Domain.DataTransferObjects;
using Shared.Domain.Exceptions;
using System.Net;

namespace Shared.Api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger _logger;
    private readonly IJsonSerializer _jsonSerializer;

    public ExceptionMiddleware(RequestDelegate next, ILogger logger, IJsonSerializer jsonSerializer)
    {
        _logger = logger;
        _jsonSerializer = jsonSerializer;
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
            var exceptionResponse = new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = "Validation failed",
                Details = ex.Errors.Select(e => e.ErrorMessage)
            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            var json = _jsonSerializer.Serialize(exceptionResponse);
            await context.Response.WriteAsync(json);
        }
        catch (ExceptionBase ex)
        {
            var messages = GetMessages(ex, new List<string>());
            messages.Add(ex.StackTrace);
            _logger
                .ForContext("Details", ex.Details, true)
                .ForContext("Message", messages, true)
                .Error(ex, "Exception {Type}", ex.GetType().Name);

            var exceptionResponse = new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                Details = ex.Details
            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            var json = _jsonSerializer.Serialize(exceptionResponse);
            await context.Response.WriteAsync(json);
        }
        catch (Exception ex)
        {
            var messages = GetMessages(ex, new List<string>());
            messages.Add(ex.StackTrace);
            var exceptionResponse = new ErrorResponse
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                Details = messages
            };
            _logger
                .ForContext("Message", messages, true)
                .Error(ex, "Exception {Type}", ex.GetType().Name);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
#if DEBUG
            var json = _jsonSerializer.Serialize(exceptionResponse);
            await context.Response.WriteAsync(json);
#else
            var obj = new { Message = "Something went wrong" };
            await context.Response.WriteAsync(_jsonSerializer.Serialize(obj));
#endif
        }
    }

    private static List<string> GetMessages(Exception ex, List<string> messages)
    {
        if (ex is null) return default;
        if (ex.InnerException is not null) GetMessages(ex.InnerException, messages);
        messages.Add(ex.Message);
        return messages;
    }
}
