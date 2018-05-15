using System;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class EmvProfile
    {
        [Key]
        public int EmvProfileId { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(32)]
        public string AidTerminal { get; set; }

        [StringLength(2)]
        public string TerminalType { get; set; }

        [StringLength(6)]
        public string TerminalCapabilities { get; set; }

        [StringLength(10)]
        public string AdditionalTerminalCapabilities { get; set; }

        [StringLength(10)]
        public string TerminalCountryCode { get; set; }

        [StringLength(4)]
        public string TransactionCurrencyCode { get; set; }

        [StringLength(2)]
        public string TransactionCurrencyExponent { get; set; }

        [StringLength(8)]
        public string ThresholdValueForBiasedRandomSelection { get; set; }

        [StringLength(38)]
        public string Ddol { get; set; }

        [StringLength(38)]
        public string Tdol { get; set; }

        [StringLength(2)]
        public string MaxTargetPercUsedForBiasedRandomSel { get; set; }

        [StringLength(2)]
        public string TargetPercUsedForRandomSelection { get; set; }

        [StringLength(10)]
        public string TacDefault { get; set; }

        [StringLength(10)]
        public string TacDenial { get; set; }

        [StringLength(10)]
        public string TacOnline { get; set; }

        [StringLength(4)]
        public string TerminalApplicationVersionNumber { get; set; }
        public decimal? EmvTerminalFloorLimit { get; set; }

        [StringLength(2)]
        public string ApplicationSelectionIndicator { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
    }
}
