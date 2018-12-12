using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.Swagger;

namespace TmsWebAPI.Configurations
{
    public static class Swagger
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info
                {
                    Version = "v1",
                    Title = "CardIxTms",
                    Description = "Swagger",
                    TermsOfService = "CardIxTms Swagger -Verisoft",
                    Contact = new Contact
                    {
                        Name = "Verisoft",
                        Email = string.Empty,
                        Url = "www.verisoft.com"
                    }
                });
                c.AddSecurityDefinition("Bearer", new ApiKeyScheme
                {
                    In = "header",
                    Description = "Please enter JWT with Bearer into field",
                    Name = "Authorization",
                    Type = "apiKey"
                });
                c.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>>
                {
                    {"Bearer", Enumerable.Empty<string>()},
                });
            });

            return services;
        }
    }
}