using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model

{
    public partial class TerminalAcquirerMap
    {
        public int TerminalAcquirerMapId { get; set; }
        public int TerminalId { get; set; }
        public int AcquirerId { get; set; }
        public string AcquirerTerminalCode { get; set; }
        public string AcquirerMerchantNo { get; set; }
        public int BrandShare { get; set; }
        public string ReceiptCode { get; set; }
        public string MerchantSlipName { get; set; }
        public string MerchantSlipAddress { get; set; }
        public string MerchantCity { get; set; }
        public string MerchantPhone { get; set; }
        public int Mcg { get; set; }
        public string Mcc { get; set; }
        public string Tcc { get; set; }
        public string TerminalSupportPhone { get; set; }
        public string TerminalAutorisationPhone { get; set; }
        public string SocialSecurityNumber { get; set; }
        public string Taxnumber { get; set; }
        public string Taxoffice { get; set; }
        public string Rfu { get; set; }
        public decimal? DoktorPosKdvOrani { get; set; }
        public decimal? DoktorPosStopajOrani { get; set; }
        public decimal? OfflineSurchargeOrani { get; set; }
        public string DefaultCurrency { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public Acquirer Acquirer { get; set; }
        public Constant BrandShareNavigation { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public MerchantCategoryGroup McgNavigation { get; set; }
        public Constant StatusNavigation { get; set; }
        public Terminal Terminal { get; set; }
    }
}
