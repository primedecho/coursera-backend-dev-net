using System.Text.Json;
using Microsoft.Extensions.Options;
using UserManagementAPI.Configuration;

namespace UserManagementAPI.Middleware;

public sealed class TokenAuthenticationMiddleware(
    RequestDelegate next,
    IOptions<ApiAuthOptions> authOptions,
    ILogger<TokenAuthenticationMiddleware> logger)
{
    private readonly ApiAuthOptions _auth = authOptions.Value;

    public async Task InvokeAsync(HttpContext context)
    {
        if (!RequiresAuthentication(context.Request.Path))
        {
            await next(context);
            return;
        }

        if (!TryGetBearerToken(context, out var token) ||
            string.IsNullOrWhiteSpace(_auth.ApiToken) ||
            !string.Equals(token, _auth.ApiToken, StringComparison.Ordinal))
        {
            logger.LogWarning(
                "Unauthorized API request {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteUnauthorizedAsync(context);
            return;
        }

        await next(context);
    }

    private static bool RequiresAuthentication(PathString path)
    {
        return path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryGetBearerToken(HttpContext context, out string token)
    {
        token = string.Empty;
        var header = context.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(header))
        {
            return false;
        }

        const string prefix = "Bearer ";
        if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        token = header[prefix.Length..].Trim();
        return token.Length > 0;
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = "Unauthorized." }));
    }
}