using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class ProtocolCheckMiddleware
{
    private readonly RequestDelegate _next;

    public ProtocolCheckMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {

        if (!context.Request.Protocol.StartsWith("HTTP", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Unsupported protocol.");
            return;
        }
        await _next(context);
    }
}
