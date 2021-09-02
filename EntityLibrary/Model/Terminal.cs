using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Terminal
    {
        public Terminal()
        {
            Email = new HashSet<Email>();
            ResponseData = new HashSet<ResponseData>();
            Sms = new HashSet<Sms>();
            TerminalAcquirerMap = new HashSet<TerminalAcquirerMap>();
            TerminalDevice = new HashSet<TerminalDevice>();
        }

        public int TerminalId { get; set; }
        public string TerminalCode { get; set; }
        public int MerchantId { get; set; }
        public int CommunicationId { get; set; }
        public int Mcg { get; set; }
        public string Mcc { get; set; }
        public string StoreNo { get; set; }
        public string EcrNo { get; set; }
        public string SlipName { get; set; }
        public string Slogan { get; set; }
        public string Logo { get; set; }
        public string Message { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }
        public int ModelId { get; set; }
        public string SerialNo { get; set; }
        public DateTime? InstallationDate { get; set; }
        public string Ksn { get; set; }
        public string Tpk { get; set; }
        public string Bat { get; set; }
        public string Seq { get; set; }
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
        public string TmkIdPrefix { get; set; }
        public string TmkIdSeq { get; set; }
        public string PosApplicationVersion { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }
        public string ApkVersion { get; set; }
        public DateTime? DateOfInitialization { get; set; }
        public DateTime? LastParameterDownload { get; set; }
        public DateTime? DateOfDeactivation { get; set; }
        public DateTime? LastEodDate { get; set; }

        public virtual Communication Communication { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual MerchantCategoryGroup McgNavigation { get; set; }
        public virtual Merchant Merchant { get; set; }
        public virtual Constant Model { get; set; }
        public virtual Constant PaymentDelayType { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<Email> Email { get; set; }
        public virtual ICollection<ResponseData> ResponseData { get; set; }
        public virtual ICollection<Sms> Sms { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
        public virtual ICollection<TerminalDevice> TerminalDevice { get; set; }
    }
}
