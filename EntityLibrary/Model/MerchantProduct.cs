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

        public Category Category { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Merchant Merchant { get; set; }
        public Product Product { get; set; }
    }
}
