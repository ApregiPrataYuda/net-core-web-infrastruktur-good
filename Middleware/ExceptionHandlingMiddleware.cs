using System.Text.Json;
using backendCoreNet.Helpers;

namespace backendCoreNet.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;                       // Middleware berikutnya di pipeline
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // Dipanggil otomatis untuk setiap request
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);   // Teruskan request; kalau ada exception di bawah, jatuh ke catch
        }
        // URUTAN PENTING: yang spesifik dulu, Exception umum paling akhir
        catch (ValidationException ex)
        {
            // Data tidak valid / tidak ditemukan -> 400
            await WriteResponse(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (DuplicateDataException ex)
        {
            // Data kembar -> 409
            await WriteResponse(context, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (UnauthorizedException ex)
        {
            // Login gagal / tidak berhak -> 401
            await WriteResponse(context, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (Exception ex)
        {
            // Error tak terduga: catat detailnya di log, tapi JANGAN bocorkan ke client
            _logger.LogError(ex, "Unhandled exception");
            await WriteResponse(context, StatusCodes.Status500InternalServerError,
                "Terjadi kesalahan pada server.");
        }
    }

    // Menulis respons JSON seragam (memakai ApiResponse)
    private static async Task WriteResponse(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var body = ApiResponse<object>.Fail(message);
        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase   // success, message, data
        });
        await context.Response.WriteAsync(json);
    }
}