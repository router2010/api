using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Currency
    {
        [Key]
        public int CurrencyId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(3)]
        public string Alphabeticcode { get; set; }

        [Required]
        [StringLength(3)]
        public string Numericcode { get; set; }

        [StringLength(1)]
        public string Minorunit { get; set; }
        public bool Isfundyesno { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
    }
}
