using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class MerchantProduct
    {
        public int MerchantId { get; set; }
        public int CategoryId { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }

        public virtual Category Category { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Merchant Merchant { get; set; }
        public virtual Product Product { get; set; }
    }
}
