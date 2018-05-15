using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class NetworkMessages
    {
        [Key]
        public long NetworkMessagesId { get; set; }

        [Required]
        [StringLength(6)]
        public string Mti { get; set; }

        [Required]
        [StringLength(6)]
        public string ProcessingCode { get; set; }

        [Required]
        [StringLength(6)]
        public string Stan { get; set; }

        [StringLength(12)]
        public string RetRefno { get; set; }

        [StringLength(50)]
        public string TerminalSerialNo { get; set; }

        [StringLength(15)]
        public string TerminalCode { get; set; }
        public DateTime Txdate { get; set; }
        public DateTime TxHostDate { get; set; }
        public DateTime TxUtcDate { get; set; }

        [Required]
        public string IsoMessage { get; set; }

        [Required]
        [StringLength(2)]
        public string ResponseCode { get; set; }

        [Required]
        [StringLength(4)]
        public string InternalResponseCode { get; set; }

        [Required]
        [StringLength(250)]
        public string InternalErrorMessage { get; set; }
        public string ErrorMessage { get; set; }
    }
}
