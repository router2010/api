using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Copybin
    {
        [Key]
        public int BinId { get; set; }
        public int IssuerId { get; set; }
        public int? AcquirerId { get; set; }
        public int BrandId { get; set; }
        public int SharedBrandId { get; set; }
        public int CardTypeId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(10)]
        public string BinNumber { get; set; }
        public int? BrandShare { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int? Status { get; set; }
    }
}
