using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class TerminalAcquirerMap
    {
        [Key]
        public int TerminalAcquirerMapId { get; set; }
        public int TerminalId { get; set; }
        public int AcquirerId { get; set; }

        [Required]
        [StringLength(8)]
        public string AcquirerTerminalCode { get; set; }

        [Required]
        [StringLength(15)]
        public string AcquirerMerchantNo { get; set; }
        public int BrandShare { get; set; }

        [Required]
        [StringLength(2)]
        public string ReceiptCode { get; set; }

        [Required]
        [StringLength(40)]
        public string MerchantSlipName { get; set; }

        [Required]
        [StringLength(164)]
        public string MerchantSlipAddress { get; set; }

        [Required]
        [StringLength(20)]
        public string MerchantCity { get; set; }

        [Required]
        [StringLength(20)]
        public string MerchantPhone { get; set; }
        public int Mcg { get; set; }

        [Required]
        [StringLength(4)]
        public string Mcc { get; set; }

        [Required]
        [StringLength(2)]
        public string Tcc { get; set; }

        [Required]
        [StringLength(10)]
        public string TerminalSupportPhone { get; set; }

        [Required]
        [StringLength(10)]
        public string TerminalAutorisationPhone { get; set; }

        [Required]
        [StringLength(11)]
        public string SocialSecurityNumber { get; set; }

        [Required]
        [StringLength(10)]
        public string Taxnumber { get; set; }

        [Required]
        [StringLength(20)]
        public string Taxoffice { get; set; }

        [StringLength(1)]
        public string Rfu { get; set; }
        public decimal? DoktorPosKdvOrani { get; set; }
        public decimal? DoktorPosStopajOrani { get; set; }
        public decimal? OfflineSurchargeOrani { get; set; }

        [Required]
        [StringLength(3)]
        public string DefaultCurrency { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int? Status { get; set; }

        public Acquirer Acquirer { get; set; }
        public Constant BrandShareNavigation { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public MerchantCategoryGroup McgNavigation { get; set; }
        public Constant StatusNavigation { get; set; }
        public Terminal Terminal { get; set; }
    }
}
