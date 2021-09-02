using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Configurations;
using TmsWebAPI.Infrastructure;
using Verisoft.EntityLibrary;
using Serilog.Events;
using Serilog;
using System.IO;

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

            var appConfig = new ConfigurationBuilder()
           .SetBasePath(Directory.GetCurrentDirectory())
           .AddJsonFile(path: "appsettings.json", optional: false, reloadOnChange: true)
           .Build();

            int? countLimit = null;
            if (!string.Equals(configuration.GetSection("SeriLogger")["retainedFileCountLimit"], "null", System.StringComparison.OrdinalIgnoreCase))
                countLimit = int.Parse(configuration.GetSection("SeriLogger")["retainedFileCountLimit"]);

          
            
            Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(appConfig)
                   .Enrich.FromLogContext()
                   .Enrich.WithProperty(configuration.GetSection("SeriLogger")["Project"], configuration.GetSection("SeriLogger")["ProjectName"])
                   .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                   .MinimumLevel.Override("System", LogEventLevel.Information)
                   .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", Serilog.Events.LogEventLevel.Warning)
                   .WriteTo.RollingFile(configuration.GetSection("SeriLogger")["LocalBufferBaseFilename"], LogEventLevel.Information, retainedFileCountLimit: countLimit)
                 
                  .CreateLogger();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<TmsContext>(options => options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.AddAuthentication(Configuration);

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

            services.Configure<ApplicationSettings>(Configuration.GetSection("ApplicationSettings"));
            services.Configure<SmtpSettings>(Configuration.GetSection("SmtpSettings"));
            services.Configure<BearerTokenInfo>(Configuration.GetSection("BearerTokenInfo"));

            services.AddAutoMapper();

            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwagger();

            AutoMapperConfiguration.Init();

            services.AddDependencies();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, Microsoft.Extensions.Logging.ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseMiddleware<SerilogRequestLogger>();
            loggerFactory.AddSerilog();//serilog servisini eklediğimiz yer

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


          
            app.UseMvc();
        }
    }
}