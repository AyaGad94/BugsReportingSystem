using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using System.Threading.Tasks;

namespace BRS.WebFramework.Middleware
{
    public class RequestCultureMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestCultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Check for ?lang= query parameter
            var langQuery = context.Request.Query["lang"].ToString();
            if (!string.IsNullOrEmpty(langQuery))
            {
                try
                {
                    var culture = new CultureInfo(langQuery);
                    CultureInfo.CurrentCulture = culture;
                    CultureInfo.CurrentUICulture = culture;
                }
                catch (CultureNotFoundException)
                {
                    // Ignore invalid culture
                }
            }

            await _next(context);
        }
    }
}
