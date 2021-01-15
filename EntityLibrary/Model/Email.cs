using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Email
    {
        public Email()
        {
            Attachment = new HashSet<Attachment>();
        }

        public long EmailId { get; set; }
        public int EmailsenderId { get; set; }
        public int DeviceType { get; set; }
        public int TerminalId { get; set; }
        public int Priority { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }

        public string TraceNo { get; set; }
        public string SecurityCode { get; set; }
        public int Status { get; set; }
        public string Sendservice { get; set; }
        public DateTime? Senddate { get; set; }
        public string Result { get; set; }
        public DateTime Insertdate { get; set; }

        public virtual Emailsender Emailsender { get; set; }
        public virtual Terminal Terminal { get; set; }
        public virtual ICollection<Attachment> Attachment { get; set; }
    }
}
