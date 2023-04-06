namespace CommonTypes
{
    public static class Enums
    {
        public enum Flag
        {
            ANY = 0,
            ACTIVE = 1,
            PASSIVE = 2,
            INACTIVE = 1035
        }

        public enum PaymentDelayType
        {
            NextDay = 6,
            NDaysLater = 7,
            Weekly = 8
        }

        public enum UserType
        {
            Administrator = 19,
            Normal = 20
        }

        public enum ObjectType
        {
            Merchant = 3,
            Terminal = 4,
            BIN = 1033,
            TerminalAcquirer = 2040
        }

        public enum TableType
        {
            VTERM = 2045,
            VEOD = 2055,
            VCOM = 2056,
            VBIN = 2057,
            VEMVCON = 2058,
            VEMVCAK = 3066
        }

        public enum ContactInfoType
        {
            General = 5
        }

        public enum PermissionType
        {
            Permission = 2050,
            Option = 2051
        }

        public enum TerminalAcquirerStatus
        {
            Active = 2041,
            Passive = 2043
        }

        public enum DeviceType
        {
            Android = 3094,
            Iphone = 3095,
            Flypos = 3111,
            Sp121 = 5148
        }
        public enum NotifyType
        {
            Success,
            Error,
            Warning
        }

        public enum EODTransactionType
        {
            Summary = 0,
            EOD = 1,
        }
    }
}