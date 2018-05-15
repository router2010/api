using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class AuditLog
    {
        public AuditLog()
        {
            AuditLogDetail = new HashSet<AuditLogDetail>();
        }

        [Key]
        public long AuditLogId { get; set; }
        public int? UserId { get; set; }
        public DateTime Eventdateutc { get; set; }
        public string Eventtype { get; set; }

        [Required]
        [StringLength(512)]
        public string Typefullname { get; set; }

        [Required]
        [StringLength(256)]
        public string PrimaryKeyId { get; set; }

        public User User { get; set; }
        public ICollection<AuditLogDetail> AuditLogDetail { get; set; }
    }
}
