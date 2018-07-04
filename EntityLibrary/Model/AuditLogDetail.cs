using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class AuditLogDetail
    {
        public long AuditLogDetailId { get; set; }
        public long AuditLogId { get; set; }
        public string Propertyname { get; set; }
        public string Originalvalue { get; set; }
        public string Newvalue { get; set; }

        public AuditLog AuditLog { get; set; }
    }
}
