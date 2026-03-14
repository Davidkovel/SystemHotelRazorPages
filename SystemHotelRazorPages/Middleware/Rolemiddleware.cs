namespace SystemHotelRazorPages.Middleware;

/// <summary>
/// Контроль доступу за роллю:
///   admin → всі сторінки
///   user  → всі, крім /Admin/*
///   guest → тільки публічні (обробляє AuthMiddleware)
/// </summary>
public class RoleMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly string[] _adminOnlyPaths =
    {
        "/Admin",
        "/Users/Management"
    };

    public RoleMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        var path = ctx.Request.Path.Value ?? "/";
        var role = ctx.Session.GetString("UserRole") ?? "guest";

        // admin — повний доступ
        if (role == "admin")
        {
            await _next(ctx);
            return;
        }

        // user — все крім /Admin/*
        if (role == "user")
        {
            if (_adminOnlyPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                ctx.Response.Redirect("/Index");
                return;
            }
            await _next(ctx);
            return;
        }

        // guest — AuthMiddleware вже обробив публічні
        await _next(ctx);
    }
}