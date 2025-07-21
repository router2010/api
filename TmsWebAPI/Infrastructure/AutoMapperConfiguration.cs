using AutoMapper;
using TmsWebAPI.Models.Issuer;
using TmsWebAPI.Models.TransactionHost;
using Verisoft.Applications.BackOffice.Models.Acquirer;
using Verisoft.Applications.BackOffice.Models.Bins;
using Verisoft.Applications.BackOffice.Models.CAPublicKey;
using Verisoft.Applications.BackOffice.Models.Communication;
using Verisoft.Applications.BackOffice.Models.Constant;
using Verisoft.Applications.BackOffice.Models.ContactInfo;
using Verisoft.Applications.BackOffice.Models.EmvProfile;
using Verisoft.Applications.BackOffice.Models.Home;
using Verisoft.Applications.BackOffice.Models.Merchant;
using Verisoft.Applications.BackOffice.Models.Permission;
using Verisoft.Applications.BackOffice.Models.PermissionProperty;
using Verisoft.Applications.BackOffice.Models.Terminal;
using Verisoft.Applications.BackOffice.Models.TerminalAcquirer;
using Verisoft.Applications.BackOffice.Models.User;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Merchant.Model;

namespace TmsWebAPI.Infrastructure
{
    public static class AutoMapperConfiguration
    {
        private static MapperConfiguration _mapperConfiguration;
        private static IMapper _mapper;

        /// <summary>
        /// Initialize mapper
        /// </summary> 
        public static void Init()
        {
            _mapperConfiguration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Acquirer, AcquirerEditModel>().ReverseMap();
                cfg.CreateMap<Acquirer, AcquirerGridModel>()
                    .ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay)); //

                cfg.CreateMap<Issuer, IssuerEditModel>().ReverseMap();
                cfg.CreateMap<Issuer, IssuerGridModel>()
                    .ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<User, UserEditModel>().ReverseMap()
                    .ForMember(dest => dest.Password, opt => opt.Condition(src => (!string.IsNullOrEmpty(src.PASSWORD))));
                cfg.CreateMap<User, UserGridModel>()
                    .ForMember(r => r.USERTYPE, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay))
                    .ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<Constant, ConstantEditModel>().ReverseMap();
                cfg.CreateMap<Constant, ConstantGridModel>().ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<Permission, PermissionEditModel>().ReverseMap();
                cfg.CreateMap<Permission, PermissionGridModel>().ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<Terminal, TerminalEditModel>().ReverseMap();
                cfg.CreateMap<Terminal, TerminalGridModel>()
                    .ForMember(r => r.MERCHANT_NAME, des => des.MapFrom(r => string.Format("{0} - {1}", r.Merchant.MerchantCode, r.Merchant.Name)))
                    .ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<Contactinfo, ContactInfoEditModel>().ReverseMap()
                    .ForMember(r => r.ContactinfoId, des => des.Ignore());

                cfg.CreateMap<PermissionProperty, PermissionPropertyEditModel>().ReverseMap();

                cfg.CreateMap<TerminalAcquirerMap, TerminalAcquirerEditModel>().ReverseMap();
                cfg.CreateMap<TerminalAcquirerMap, TerminalAcquirerGridModel>()
                    .ForMember(r => r.ACQUIRER_NAME, des => des.MapFrom(r => r.Acquirer.Name))
                    .ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<Merchant, MerchantEditModel>().ReverseMap();
                cfg.CreateMap<MerchantDisplayModel, MerchantGridModel>()
                    .ForMember(r => r.MERCHANT_CATEGORY, des => des.MapFrom(r => string.Format("{0} - {1}", r.MERCHANT_CATEGORY_CODE, r.MERCHANT_CATEGORY_NAME)));

                cfg.CreateMap<Bin, BinEditModel>().ReverseMap();
                cfg.CreateMap<Bin, BinGridModel>()
                    .ForMember(r => r.ISSUER, des => des.MapFrom(r => string.Format("{0} - {1}", r.Issuer.IssuerCode, r.Issuer.Name)))
                    .ForMember(r => r.ACQUIRER, des => des.MapFrom(r => string.Format("{0} - {1}", r.Acquirer.AcquirerCode, r.Acquirer.Name)))
                    .ForMember(r => r.BRAND, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay))
                    .ForMember(r => r.CARD_TYPE, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay))
                    .ForMember(r => r.SHARED_BRAND, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay))
                    .ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<Communication, CommunicationEditModel>().ReverseMap();
                cfg.CreateMap<Communication, CommunicationGridModel>().ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<EmvProfile, EmvProfileEditModel>().ForMember(r => r.EMV_TERMINAL_FLOOR_LIMIT, des => des.MapFrom(r => decimal.Round(r.EmvTerminalFloorLimit.GetValueOrDefault(), 2))).ReverseMap();
                cfg.CreateMap<EmvProfile, EmvProfileGridModel>().ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));

                cfg.CreateMap<NetworkMessages, NetworkMessageStaticGridModel>();

                cfg.CreateMap<CaPublicKeys, CAPublicKeyEditModel>().ReverseMap();
                cfg.CreateMap<CaPublicKeys, CAPublicKeyGridModel>().ForMember(r => r.STATUS, des => des.MapFrom(r => r.StatusNavigation.ConstantDisplay));
                cfg.CreateMap<TransactionHost, TransactionHostModel>().ReverseMap();
                cfg.CreateMap<TransactionHost, TransactionHostModel>();

            });
            _mapper = _mapperConfiguration.CreateMapper();
        }

        /// <summary>
        /// Mapper
        /// </summary>
        public static IMapper Mapper
        {
            get
            {
                return _mapper;
            }
        }
        /// <summary>
        /// Mapper configuration
        /// </summary>
        public static MapperConfiguration MapperConfiguration
        {
            get
            {
                return _mapperConfiguration;
            }
        }
    }
}
