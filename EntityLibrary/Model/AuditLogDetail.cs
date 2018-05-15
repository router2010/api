using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class AuditLogDetail
    {
        [Key]
        public long AuditLogDetailId { get; set; }
        public long AuditLogId { get; set; }

        [Required]
        [StringLength(256)]
        public string Propertyname { get; set; }
        public string Originalvalue { get; set; }
        public string Newvalue { get; set; }

        public AuditLog AuditLog { get; set; }
    }
}
