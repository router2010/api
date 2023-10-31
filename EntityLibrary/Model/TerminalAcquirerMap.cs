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
        public string PostCode { get; set; }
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
        public decimal? SaleMinimumAmount { get; set; }
        public decimal? SaleMaximumAmount { get; set; }
        public int? SaleMaximumCount { get; set; }
        public decimal? CancelMinimumAmount { get; set; }
        public decimal? CancelMaximumAmount { get; set; }
        public int? CancelMaximumCount { get; set; }
        public decimal? ReturnMinimumAmount { get; set; }
        public decimal? ReturnMaximumAmount { get; set; }
        public int? ReturnMaximumCount { get; set; }
        public decimal? SaleDailyMaximumAmount { get; set; }
        public int? SaleDailyMaximumCount { get; set; }
        public decimal? CancelDailyMaximumAmount { get; set; }
        public int? CancelDailyMaximumCount { get; set; }
        public decimal? ReturnDailyMaximumAmount { get; set; }
        public int? ReturnDailyMaximumCount { get; set; }
        public int? TransactionCategoryCodeId { get; set; }

        public virtual Acquirer Acquirer { get; set; }
        public virtual Constant BrandShareNavigation { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual MerchantCategoryGroup McgNavigation { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual Terminal Terminal { get; set; }
        public virtual TransactionCategoryCode TransactionCategoryCode { get; set; }
    }
}
