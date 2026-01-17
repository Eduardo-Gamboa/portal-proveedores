namespace SupplierPortal.Middleware;

/// <summary>
/// Middleware para agregar headers de seguridad HTTP a todas las respuestas.
/// Implementa protección contra ataques comunes (XSS, Clickjacking, MIME sniffing, etc.)
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // X-Content-Type-Options: Previene MIME type sniffing
        // Evita que el navegador "adivine" el tipo de contenido
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

        // X-Frame-Options: Protege contra Clickjacking
        // SAMEORIGIN permite iframes del mismo origen, DENY bloquea todos
        context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");

        // X-XSS-Protection: Habilita el filtro XSS del navegador
        // mode=block detiene la renderización si se detecta XSS
        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");

        // Referrer-Policy: Controla cuánta información de referrer se envía
        // strict-origin-when-cross-origin: URL completa en mismo origen, solo origen en cross-origin
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

        // Permissions-Policy: Controla qué features del navegador se permiten
        // Deshabilita geolocation, microphone y camera por defecto
        context.Response.Headers.Append(
            "Permissions-Policy",
            "geolocation=(), microphone=(), camera=()"
        );

        // Content-Security-Policy: Política de seguridad de contenido básica
        // unsafe-inline y unsafe-eval son necesarios para Blazor Server
        // cdnjs.cloudflare.com permitido para Font Awesome
        context.Response.Headers.Append(
            "Content-Security-Policy",
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline' 'unsafe-eval'; " +
            "style-src 'self' 'unsafe-inline' https://cdnjs.cloudflare.com; " +
            "img-src 'self' data: https:; " +
            "font-src 'self' data: https://cdnjs.cloudflare.com; " +
            "connect-src 'self'; " +
            "frame-ancestors 'self';"
        );

        // Strict-Transport-Security: Fuerza HTTPS (solo en producción)
        // max-age=31536000 (1 año), includeSubDomains para subdominios
        if (!context.Request.IsHttps && context.Request.Host.Host != "localhost")
        {
            // Si no es HTTPS y no es localhost, agregar HSTS
            context.Response.Headers.Append(
                "Strict-Transport-Security",
                "max-age=31536000; includeSubDomains"
            );
        }

        await _next(context);
    }
}

/// <summary>
/// Extension method para registrar el middleware de security headers
/// </summary>
public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
