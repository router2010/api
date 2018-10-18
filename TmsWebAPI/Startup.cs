using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Security.Bearer.Helpers;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Infrastructure;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services;
using Verisoft.Modules.Services.Acquirer.Atom;
using Verisoft.Modules.Services.BIN_;
using Verisoft.Modules.Services.BIN_.Atom;
using Verisoft.Modules.Services.CAPublicKeys;
using Verisoft.Modules.Services.CAPublicKeys.Atom;
using Verisoft.Modules.Services.Commission;
using Verisoft.Modules.Services.Commission.Atom;
using Verisoft.Modules.Services.Communication;
using Verisoft.Modules.Services.Communication.Atom;
using Verisoft.Modules.Services.Constant;
using Verisoft.Modules.Services.Constant.Atom;
using Verisoft.Modules.Services.ContactInfo;
using Verisoft.Modules.Services.ContactInfo.Atom;
using Verisoft.Modules.Services.Currency;
using Verisoft.Modules.Services.Currency.Atom;
using Verisoft.Modules.Services.EmvProfile;
using Verisoft.Modules.Services.EmvProfile.Atom;
using Verisoft.Modules.Services.Issuer;
using Verisoft.Modules.Services.Issuer.Atom;
using Verisoft.Modules.Services.Log;
using Verisoft.Modules.Services.Log.Atom;
using Verisoft.Modules.Services.Merchant;
using Verisoft.Modules.Services.Merchant.Atom;
using Verisoft.Modules.Services.NetworkMessage;
using Verisoft.Modules.Services.NetworkMessage.Atom;
using Verisoft.Modules.Services.Permission;
using Verisoft.Modules.Services.Permission.Atom;
using Verisoft.Modules.Services.ResponseCode;
using Verisoft.Modules.Services.ResponseCode.Atom;
using Verisoft.Modules.Services.ResponseData;
using Verisoft.Modules.Services.ResponseData.Atom;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI
{
    public class Startup
    {
        private readonly int? _httpsPort;

        public Startup(IConfiguration configuration, IHostingEnvironment env)
        {
            Configuration = configuration;

            if (env.IsDevelopment())
            {
                var launchJsonConfig = new ConfigurationBuilder()
                    .SetBasePath(env.ContentRootPath)
                    .AddJsonFile("Properties\\launchsettings.json")
                    .Build();

                _httpsPort = launchJsonConfig.GetValue<int>("iisSettings:iisExpress:sslPort");
            }
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<TmsContext>(options => options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                   .AddJwtBearer(options =>
                   {
                       options.TokenValidationParameters = new TokenValidationParameters
                       {
                           ValidateIssuer = true,
                           ValidateAudience = true,
                           ValidateLifetime = true,
                           ValidateIssuerSigningKey = true,

                           ValidIssuer = Configuration.GetSection("BearerTokenInfo:Issuer").Value,
                           ValidAudience = Configuration.GetSection("BearerTokenInfo:Audience").Value,
                           IssuerSigningKey = JwtSecurityKey.Create(Configuration.GetSection("BearerTokenInfo:SecurityKey").Value)
                       };

                       options.Events = new JwtBearerEvents
                       {
                           OnAuthenticationFailed = context =>
                           {
                               Console.WriteLine("OnAuthenticationFailed: " + context.Exception.Message);
                               return Task.CompletedTask;
                           },
                           OnTokenValidated = context =>
                           {
                               Console.WriteLine("OnTokenValidated: " + context.SecurityToken);
                               return Task.CompletedTask;
                           }
                       };
                   });

            services.AddRouting(opt => opt.LowercaseUrls = true);

            services.AddAuthorization(options =>
            {
                options.AddPolicy("Member", policy => policy.RequireClaim("MembershipId"));
            });

            services.AddMvc(opt =>
            {

                opt.SslPort = _httpsPort;
                // Force the clients for https
                opt.Filters.Add(typeof(RequireHttpsAttribute));

            }).AddJsonOptions(options =>
            {
                options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
            });

            services.AddOptions();
            services.Configure<SmtpSettings>(Configuration.GetSection("SmtpSettings"));
            services.Configure<BearerTokenInfo>(Configuration.GetSection("BearerTokenInfo"));

            services.AddAutoMapper();

            // Register the Swagger generator, defining 1 or more Swagger documents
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
                c.AddSecurityDefinition("Bearer", new ApiKeyScheme { In = "header", Description = "Please enter JWT with Bearer into field", Name = "Authorization", Type = "apiKey" });
                c.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>> {
                { "Bearer", Enumerable.Empty<string>() },
            });
            });

            AutoMapperConfiguration.Init();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAcquirerRepository, AcquirerService>();
            services.AddScoped<IBinRepository, BinService>();
            services.AddScoped<ICAPublicKeyRepository, CAPublicKeyService>();
            services.AddScoped<ICommissionRepository, CommissionService>();
            services.AddScoped<ICommunicationRepository, CommunicationService>();
            services.AddScoped<IConstantRepository, ConstantService>();
            services.AddScoped<IContactInfoRepository, ContactInfoService>();
            services.AddScoped<ICurrencyRepository, CurrencyService>();
            services.AddScoped<IEmvProfileRepository, EmvProfileService>();
            services.AddScoped<IIssuerRepository, IssuerService>();
            services.AddScoped<IMerchantRepository, MerchantService>();
            services.AddScoped<INetworkMessageRepository, NetworkMessageService>();
            services.AddScoped<IPermissionRepository, PermissionService>();
            services.AddScoped<IResponseCodeRepository, ResponseCodeService>();
            services.AddScoped<IResponseDataRepository, ResponseDataService>();
            services.AddScoped<ILogRepository, LogService>();
            services.AddSingleton<Log.ILogger, Log.NLogLogger>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();

            app.UseAuthentication();

            //app.UseCors("EnableCors");

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), 
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            var jsonExceptionMiddleware = new JsonExceptionMiddleware(
                app.ApplicationServices.GetRequiredService<IHostingEnvironment>(),
                app.ApplicationServices.GetRequiredService<Log.ILogger>());

            app.UseExceptionHandler(new ExceptionHandlerOptions
            {
                ExceptionHandler = jsonExceptionMiddleware.Invoke
            });

            app.UseMvc(routes =>
            {
                routes.MapRoute("default", "{controller=Acquirer}/{action=Index}/{id?}");
            });
        }
    }
}