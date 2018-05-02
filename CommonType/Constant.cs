namespace Verisoft.CommonModules.CommonTypes
{
    public static class Constant
    {
        public static readonly string Flag = "FLAG";
        public static readonly string ObjectType = "OBJECT_TYPE";
        public static readonly string ContactInfoType = "CONTACTINFO_TYPE";
        public static readonly string PaymentDelayType = "PAYMENT_DELAY_TYPE";
        public static readonly string Brand = "BRAND";
        public static readonly string BrandShare = "BRAND_SHARE";
        public static readonly string ProductType = "PRODUCT_TYPE";
        public static readonly string UserType = "USER_TYPE";
        public static readonly string TerminalModel = "TERMINAL_MODEL";
        public static readonly string SharedBrand = "SHARED_BRAND";
        public static readonly string TerminalAcquirerStatus = "TERMINALACQUIRER_STATUS";
        public static readonly string ContactStatisticsStatus = "CONTACT_STATISTICS_STATUS";
    }

    public struct ObjectType
    {
        public static readonly string Merchant = "MERCHANT";
        public static readonly string Terminal = "TERMINAL";
        public static readonly string Bin = "BINS";
        public static readonly string TerminalAcquirer = "TERMINAL ACQUIRER";
    }

    public static class ParameterTableTypes
    {
        public static class VTERM
        {
            public static readonly string Name = "VTERM";
            public static readonly string Value = "0001";
            public static readonly string Version = "00000001";
        }

        public static class VBIN
        {
            public static readonly string Name = "VBIN";
            public static readonly string Value = "0002";
            public static readonly string Version = "00000001";
        }

        public static class VEOD
        {
            public static readonly string Name = "VEOD";
            public static readonly string Value = "0003";
            public static readonly string Version = "00000001";
        }

        public static class VCOM
        {
            public static readonly string Name = "VCOM";
            public static readonly string Value = "0004";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCON
        {
            public static readonly string Name = "VEMVCON";
            public static readonly string Value = "0005";
            public static readonly string Version = "00000001";
        }

        public static class VEMVCAK
        {
            public static readonly string Name = "VEMVCAK";
            public static readonly string Value = "0009";
            public static readonly string Version = "00000001";
        }
    }
}