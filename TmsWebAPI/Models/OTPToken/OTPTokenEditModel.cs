using System;

namespace TmsWebAPI.Models.OTPToken
{
    public class OTPTokenEditModel
    {
        public long OtpTokenId { get; set; }
        public string Code { get; set; }
        public DateTime Expiry { get; set; }
        public short Status { get; set; }
    }
}
