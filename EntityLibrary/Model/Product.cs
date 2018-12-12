using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Product
    {
        public Product()
        {
            MerchantProduct = new HashSet<MerchantProduct>();
        }

        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string ShortName { get; set; }
        public string Name { get; set; }
        public string ProductCode { get; set; }
        public string Upc { get; set; }
        public decimal? TaxRate { get; set; }
        public decimal? Calorie { get; set; }
        public decimal? Price { get; set; }
        public string Picture { get; set; }
        public int Displayorder { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual Category Category { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<MerchantProduct> MerchantProduct { get; set; }
    }
}
