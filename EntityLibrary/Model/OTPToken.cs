using System;

namespace Verisoft.EntityLibrary.Model
{
    public class OTPToken
    {
        public long OtpTokenId { get; set; }
        public string Code { get; set; }
        public DateTime Expiry { get; set; }
        public short Status { get; set; }
    }
}
