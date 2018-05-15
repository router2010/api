using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Terminal
    {
        public Terminal()
        {
            ResponseData = new HashSet<ResponseData>();
            TerminalAcquirerMap = new HashSet<TerminalAcquirerMap>();
        }

        [Key]
        public int TerminalId { get; set; }

        [Required]
        [StringLength(15)]
        public string TerminalCode { get; set; }
        public int MerchantId { get; set; }
        public int CommunicationId { get; set; }
        public int Mcg { get; set; }

        [Required]
        [StringLength(4)]
        public string Mcc { get; set; }

        [StringLength(20)]
        public string StoreNo { get; set; }

        [StringLength(20)]
        public string EcrNo { get; set; }

        [StringLength(40)]
        public string SlipName { get; set; }

        [StringLength(40)]
        public string Slogan { get; set; }

        [StringLength(40)]
        public string Logo { get; set; }

        [StringLength(1000)]
        public string Message { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }
        public int ModelId { get; set; }

        [Required]
        [StringLength(50)]
        public string SerialNo { get; set; }
        public DateTime? InstallationDate { get; set; }

        [StringLength(50)]
        public string Ksn { get; set; }

        [StringLength(50)]
        public string Tpk { get; set; }

        [StringLength(6)]
        public string Bat { get; set; }

        [StringLength(5)]
        public string Seq { get; set; }

        [StringLength(6)]
        public string Stan { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? MonthlyRent { get; set; }
        public decimal? MonthlyFee { get; set; }
        public decimal? Deposit { get; set; }
        public bool Sale { get; set; }
        public bool Cashback { get; set; }
        public bool Return { get; set; }
        public bool Moto { get; set; }
        public bool Cancel { get; set; }
        public bool Avs { get; set; }
        public bool Tip { get; set; }
        public bool Preauth { get; set; }
        public bool Precomp { get; set; }
        public bool Debit { get; set; }
        public bool Credit { get; set; }
        public bool Prepaid { get; set; }
        public bool Gift { get; set; }
        public bool Bonus { get; set; }
        public bool Install { get; set; }
        public bool Pin { get; set; }
        public bool Cless { get; set; }
        public bool Topup { get; set; }
        public decimal? TipRange1 { get; set; }
        public decimal? TipRange2 { get; set; }
        public decimal? TipRange3 { get; set; }
        public string AdminPassword { get; set; }
        public string Password1 { get; set; }
        public string Password2 { get; set; }
        public string Password3 { get; set; }
        public int PaymentDelayTypeId { get; set; }
        public short? PaymentTypeValue { get; set; }
        public string AccountNumber { get; set; }
        public int? MaximumNumberOfTriesSent { get; set; }
        public int? DeliveryTrialPeriod { get; set; }
        public int? SubmissionPeriod { get; set; }
        public int? ContactStatisticsStatus { get; set; }
        public int? MaximumContactStatisticsInformationAccumulation { get; set; }
        public int? MaxTransactionCountInBatch { get; set; }
        public bool AutomaticEod { get; set; }
        public TimeSpan? AutomaticEodTime { get; set; }
        public int? AutoEodMaxHandshaleTryCount { get; set; }
        public int? AutoEodMaxHandshalePeriod { get; set; }
        public int? WaitingTimeAfterManualEod { get; set; }

        [StringLength(6)]
        public string TmkIdPrefix { get; set; }

        [StringLength(8)]
        public string TmkIdSeq { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public Communication Communication { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public MerchantCategoryGroup McgNavigation { get; set; }
        public Merchant Merchant { get; set; }
        public Constant Model { get; set; }
        public Constant PaymentDelayType { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<ResponseData> ResponseData { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
    }
}
