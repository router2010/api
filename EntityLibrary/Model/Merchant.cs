using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model

{
    public partial class Merchant
    {
        public Merchant()
        {
            MerchantProduct = new HashSet<MerchantProduct>();
            Terminal = new HashSet<Terminal>();
        }

        public int MerchantId { get; set; }
        public int? ChainId { get; set; }
        public string MerchantCode { get; set; }
        public string Name { get; set; }
        public string Dba { get; set; }
        public int? Mcg { get; set; }
        public string Mcc { get; set; }
        public string Slogan { get; set; }
        public string Message { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }
        public string OtherMessage { get; set; }
        public int? PaymentDelayTypeId { get; set; }
        public short? PaymentTypeValue { get; set; }
        public string AccountNumber { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public Chain Chain { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public MerchantCategoryGroup McgNavigation { get; set; }
        public Constant PaymentDelayType { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<MerchantProduct> MerchantProduct { get; set; }
        public ICollection<Terminal> Terminal { get; set; }
    }
}
