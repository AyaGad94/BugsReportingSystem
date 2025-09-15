using System.Globalization;
using System.Security.Claims;

public class UserCultureMiddleware
{
    private readonly RequestDelegate _next;

    public UserCultureMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        string? cultureName = null;

        // First priority: query string ?lang=xx
        if (context.Request.Query.TryGetValue("lang", out var langQuery))
        {
            cultureName = NormalizeToCulture(langQuery!);
        }
        // Second priority: JWT claim
        else if (context.User?.Identity?.IsAuthenticated == true)
        {
            var claim = context.User.FindFirst("lang");
            if (claim != null)
                cultureName = NormalizeToCulture(claim.Value);
        }

        if (!string.IsNullOrEmpty(cultureName))
        {
            var culture = new CultureInfo(cultureName);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }

        await _next(context);
    }

    private static string NormalizeToCulture(string? value) =>
        (value ?? "").ToLowerInvariant() switch
        {
            "ar" => "ar-EG",
            "ar-eg" => "ar-EG",
            "en-us" => "en",
            "en" => "en",
            _ => "en"
        };
}
