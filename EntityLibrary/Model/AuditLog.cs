using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class AuditLog
    {
        public AuditLog()
        {
            AuditLogDetail = new HashSet<AuditLogDetail>();
        }

        public long AuditLogId { get; set; }
        public int? UserId { get; set; }
        public DateTime Eventdateutc { get; set; }
        public string Eventtype { get; set; }
        public string Typefullname { get; set; }
        public long PrimaryKeyId { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<AuditLogDetail> AuditLogDetail { get; set; }
    }
}
