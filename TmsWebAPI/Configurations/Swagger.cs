using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace TmsWebAPI.Configurations
{
    public static class Swagger
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "CardIxTms",
                    Description = "Swagger",
                    //TermsOfService = new Uri("CardIxTms Swagger -Verisoft"),
                    Contact = new OpenApiContact
                    {
                        Name = "Verisoft",
                        Email = string.Empty,
                        Url = new Uri("http://www.verisoft.com")
                    }
                });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey
                });
                //c.AddSecurityRequirement(new OpenApiSecurityRequirement
                //{
                //    new Dictionary<string, IEnumerable<string>>
                //    {
                //        {"Bearer", Enumerable.Empty<string>()},
                //    }
                //});
            });

            return services;
        }
    }
}