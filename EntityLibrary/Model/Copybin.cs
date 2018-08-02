using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model

{
    public partial class Copybin
    {
        public int BinId { get; set; }
        public int IssuerId { get; set; }
        public int? AcquirerId { get; set; }
        public int BrandId { get; set; }
        public int SharedBrandId { get; set; }
        public int CardTypeId { get; set; }
        public string Name { get; set; }
        public string BinNumber { get; set; }
        public int? BrandShare { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int? Status { get; set; }
    }
}
