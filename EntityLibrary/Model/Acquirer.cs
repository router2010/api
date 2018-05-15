using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Acquirer
    {
        public Acquirer()
        {
            Bin = new HashSet<Bin>();
            TerminalAcquirerMap = new HashSet<TerminalAcquirerMap>();
        }

        [Key]
        public int AcquirerId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(16)]
        public string DisplayName { get; set; }

        [StringLength(16)]
        public string ShortName { get; set; }

        [Required]
        [StringLength(4)]
        public string AcquirerCode { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<Bin> Bin { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
    }
}
