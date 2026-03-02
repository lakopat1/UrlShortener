using Microsoft.AspNetCore.Http;
using System.Text;
using System.Threading.Tasks;

namespace UrlShortener.Api.Middleware;

public class ConfigMiddleware
{
    private readonly RequestDelegate _next;

    public ConfigMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path == "/config.js")
        {
            var scheme = context.Request.Scheme;
            var host = context.Request.Host.Value;
            var pathBase = context.Request.PathBase.Value;

            var apiUrl = $"{scheme}://{host}{pathBase}";

            var config = $@"
window.config = {{
  API_URL: '{apiUrl}'
}};
";

            context.Response.ContentType = "application/javascript";
            await context.Response.WriteAsync(config, Encoding.UTF8);
            return;
        }

        await _next(context);
    }
}