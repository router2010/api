using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Sms
    {
        public int SmsId { get; set; }
        public int SmssenderId { get; set; }
        public int DeviceType { get; set; }
        public int TerminalId { get; set; }
        public int Priority { get; set; }
        public string ReceiverGsm { get; set; }
        public string Text { get; set; }
        public string TraceNo { get; set; }
        public int Status { get; set; }
        public string Sendservice { get; set; }
        public DateTime? Senddate { get; set; }
        public string Result { get; set; }
        public string Stan { get; set; }
        public string BatchNo { get; set; }
        public string Authcode { get; set; }
        public string TxDate { get; set; }
        public string TxAmount { get; set; }
        public DateTime Insertdate { get; set; }

        public virtual Smssender Smssender { get; set; }
        public virtual Terminal Terminal { get; set; }
    }
}
