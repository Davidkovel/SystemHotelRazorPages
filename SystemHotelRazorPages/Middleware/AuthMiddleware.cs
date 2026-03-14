namespace SystemHotelRazorPages.Middleware;

/// <summary>
/// Перевіряє сесію. Незалогінені користувачі бачать тільки
/// публічні сторінки — решта редірект на /Auth/Login.
/// </summary>
public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    // Сторінки доступні БЕЗ авторизації
    private static readonly HashSet<string> _publicPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/",
        "/Index",
        "/Welcome",
        "/Auth/Login",
        "/Auth/Register",
        "/AboutProject",
        "/Error"
    };

    public AuthMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        var path = ctx.Request.Path.Value ?? "/";

        // Статика — пропускаємо
        if (path.StartsWith("/css",      StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/js",       StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/lib",      StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/favicon",  StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/_framework",StringComparison.OrdinalIgnoreCase)||
            path.StartsWith("/_vs",      StringComparison.OrdinalIgnoreCase))
        {
            await _next(ctx);
            return;
        }

        // Публічна сторінка — пропускаємо
        if (IsPublic(path))
        {
            await _next(ctx);
            return;
        }

        // Перевіряємо сесію
        if (ctx.Session.GetInt32("UserId") == null)
        {
            // Зберігаємо куди хотів потрапити
            ctx.Response.Redirect($"/Auth/Login");
            return;
        }

        await _next(ctx);
    }

    private static bool IsPublic(string path) =>
        _publicPaths.Contains(path) ||
        _publicPaths.Any(p => path.StartsWith(p + "/", StringComparison.OrdinalIgnoreCase));
}