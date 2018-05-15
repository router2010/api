using System;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Commission
    {
        [Key]
        public int CommissionId { get; set; }
        public int ObjecttypeId { get; set; }
        public int ObjectId { get; set; }
        public int BrandId { get; set; }
        public int ProductTypeId { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal? Threshold { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }

        public Constant Brand { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant ProductType { get; set; }
    }
}
