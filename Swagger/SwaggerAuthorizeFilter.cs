using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Chapter.WebApi.Swagger
{
    public class SwaggerAuthorizeFilter : IOperationFilter
    {
        public void Apply(
            OpenApiOperation operation,
            OperationFilterContext context)
        {
            // Verifica se o endpoint exige autenticação
            var exigeAutenticacao = context.ApiDescription
                .ActionDescriptor
                .EndpointMetadata
                .OfType<AuthorizeAttribute>()
                .Any();

            // Verifica se permite acesso anônimo
            var permiteAnonimo = context.ApiDescription
                .ActionDescriptor
                .EndpointMetadata
                .OfType<AllowAnonymousAttribute>()
                .Any();

            // Não aplica autenticação aos endpoints públicos
            if (!exigeAutenticacao || permiteAnonimo)
            {
                return;
            }

            // Aplica o esquema Bearer somente ao endpoint protegido
            operation.Security = new List<OpenApiSecurityRequirement>
            {
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                }
            };
        }
    }
}