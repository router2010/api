using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class EmvProfile
    {
        public int EmvProfileId { get; set; }
        public string Name { get; set; }
        public string AidTerminal { get; set; }
        public string TerminalType { get; set; }
        public string TerminalCapabilities { get; set; }
        public string AdditionalTerminalCapabilities { get; set; }
        public string TerminalCountryCode { get; set; }
        public string TransactionCurrencyCode { get; set; }
        public string TransactionCurrencyExponent { get; set; }
        public string ThresholdValueForBiasedRandomSelection { get; set; }
        public string Ddol { get; set; }
        public string Tdol { get; set; }
        public string MaxTargetPercUsedForBiasedRandomSel { get; set; }
        public string TargetPercUsedForRandomSelection { get; set; }
        public string TacDefault { get; set; }
        public string TacDenial { get; set; }
        public string TacOnline { get; set; }
        public string TerminalApplicationVersionNumber { get; set; }
        public decimal? EmvTerminalFloorLimit { get; set; }
        public string ApplicationSelectionIndicator { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }
        public int TableId { get; set; }
        public string EntryPointKernelToUse { get; set; }
        public string EntryPointAidOptions { get; set; }
        public decimal? EntryPointContactlessTransactionLimit { get; set; }
        public decimal? EntryPointCvmRequiredLimit { get; set; }
        public decimal? EntryPointReaderContactlessFloorLimit { get; set; }
        public string CardDataInputCapability { get; set; }
        public string CvmCapabilityCvmRequired { get; set; }
        public string CvmCapabilityNoCvmRequired { get; set; }
        public string MessageHoldTime { get; set; }
        public decimal? ReaderContactlessFloorLimit { get; set; }
        public decimal? ReaderContactlessTransactionLimitNoOnDevice { get; set; }
        public decimal? ReaderContactlessTransactionLimitOnDevice { get; set; }
        public decimal? CvmRequiredLimit { get; set; }
        public string SecurityCapability { get; set; }
        public string TimeOutValue { get; set; }
        public string EnrtyPointTerminalQualifiers { get; set; }
        public string MaxLifetimeOfTornTransactionLogRecord { get; set; }
        public string MaxNumberOfTornTransactionLogRecords { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
    }
}
