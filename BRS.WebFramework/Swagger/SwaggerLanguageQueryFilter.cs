using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

namespace BRS.WebFramework.Swagger
{
    public class SwaggerLanguageQueryFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Ensure parameters list exists
            if (operation.Parameters == null)
                operation.Parameters = new System.Collections.Generic.List<OpenApiParameter>();

            // Add lang query parameter
            if (!operation.Parameters.Any(p => p.Name == "lang"))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "lang",
                    In = ParameterLocation.Query,
                    Description = "Language code (en or ar)",
                    Required = false
                });
            }
        }
    }
}
