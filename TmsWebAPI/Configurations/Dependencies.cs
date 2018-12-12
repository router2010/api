using Microsoft.Extensions.DependencyInjection;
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

namespace TmsWebAPI.Configurations
{
    public static class Dependencies
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services)
        {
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

            return services;
        }
    }
}