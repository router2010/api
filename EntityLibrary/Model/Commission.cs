using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Commission
    {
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

        public virtual Constant Brand { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant ProductType { get; set; }
    }
}
