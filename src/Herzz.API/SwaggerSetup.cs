using Microsoft.OpenApi;

namespace Herzz.API;

public static class SwaggerSetup
{
    private const string SchemeName = "bearer";

    public static void AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(SchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = SchemeName,
                BearerFormat = "JWT",
                Description = "Zalijepite token dobijen prijavom."
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
            });
        });
    }
}
