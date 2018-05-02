using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Security.Bearer.Helpers;
using System;
using System.Threading.Tasks;
using TmsWebAPI.Infrastructure;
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
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddDbContext<StockTrackingEntities>(options => options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                   .AddJwtBearer(options =>
                   {
                       options.TokenValidationParameters = new TokenValidationParameters
                       {
                           ValidateIssuer = true,
                           ValidateAudience = true,
                           ValidateLifetime = true,
                           ValidateIssuerSigningKey = true,

                           ValidIssuer = "TmsWebAPI",
                           ValidAudience = "TmsWebAPI",
                           IssuerSigningKey = JwtSecurityKey.Create("wdcpr5Ff5YahZdc4gfubb7pDasU9yb78")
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

            services.AddAuthorization(options =>
            {
                options.AddPolicy("Member",
                    policy => policy.RequireClaim("MembershipId"));
            });

            services.AddMvc();


            services.AddAutoMapper();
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
            services.AddScoped<INetworkMessageRespository, NetworkMessageService>();  //TODO:isim düzeltme yapılacak.
            services.AddScoped<IPermissionRepository, PermissionService>();
            services.AddScoped<IResponseCodeRepository, ResponseCodeService>();
            services.AddScoped<IResponseDataRepository, ResponseDataService>();

        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            //using (var serviceScope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
            //{
            //    var context = serviceScope.ServiceProvider.GetRequiredService<StockTrackingEntities>();
            //    context.Database.EnsureCreated();
            //}


            app.UseStaticFiles();
            app.UseAuthentication();

            app.UseMvc(routes =>
            {
                routes.MapRoute("default", "{controller=Terminal}/{action=Index}/{id?}");
            });
        }
    }
}
