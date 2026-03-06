using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BullEMVP
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var fileParams = context.MethodInfo.GetParameters()
                .Where(p => p.ParameterType == typeof(IFormFile));

            if (!fileParams.Any()) return;

            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>
                            {
                                ["robotId"] = new OpenApiSchema { Type = "string" },
                                ["latitud"] = new OpenApiSchema { Type = "number" },
                                ["longitud"] = new OpenApiSchema { Type = "number" },
                                ["imagen"] = new OpenApiSchema { Type = "string", Format = "binary" }
                            }
                        }
                    }
                }
            };
        }
    }
}