using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class IsoMessageDetail
    {
        [Key]
        public long IsoMessageDetailId { get; set; }

        public long IsoMessageId { get; set; }
        public string HostId { get; set; }
        public string SubHeader { get; set; }
        public string Tpdu { get; set; }
        public string Mti { get; set; }
        public string F01 { get; set; }
        public string F02 { get; set; }
        public string F03 { get; set; }
        public string F04 { get; set; }
        public string F05 { get; set; }
        public string F06 { get; set; }
        public string F07 { get; set; }
        public string F08 { get; set; }
        public string F09 { get; set; }
        public string F10 { get; set; }
        public string F11 { get; set; }
        public string F12 { get; set; }
        public string F13 { get; set; }
        public string F14 { get; set; }
        public string F15 { get; set; }
        public string F16 { get; set; }
        public string F17 { get; set; }
        public string F18 { get; set; }
        public string F19 { get; set; }
        public string F20 { get; set; }
        public string F21 { get; set; }
        public string F22 { get; set; }
        public string F23 { get; set; }
        public string F24 { get; set; }
        public string F25 { get; set; }
        public string F26 { get; set; }
        public string F27 { get; set; }
        public string F28 { get; set; }
        public string F29 { get; set; }
        public string F30 { get; set; }
        public string F31 { get; set; }
        public string F32 { get; set; }
        public string F33 { get; set; }
        public string F34 { get; set; }
        public string F35 { get; set; }
        public string F36 { get; set; }
        public string F37 { get; set; }
        public string F38 { get; set; }
        public string F39 { get; set; }
        public string F40 { get; set; }
        public string F41 { get; set; }
        public string F42 { get; set; }
        public string F43 { get; set; }
        public string F44 { get; set; }
        public string F45 { get; set; }
        public string F46 { get; set; }
        public string F47 { get; set; }
        public string F48 { get; set; }
        public string F49 { get; set; }
        public string F50 { get; set; }
        public string F51 { get; set; }
        public string F52 { get; set; }
        public string F53 { get; set; }
        public string F54 { get; set; }
        public string F55 { get; set; }
        public string F56 { get; set; }
        public string F57 { get; set; }
        public string F58 { get; set; }
        public string F59 { get; set; }
        public string F60 { get; set; }
        public string F61 { get; set; }
        public string F62 { get; set; }
        public string F63 { get; set; }
        public string F64 { get; set; }
        public string ResponseCode { get; set; }
        public string InternalResponseCode { get; set; }
        public string InternalErrorMessage { get; set; }
        public string RawIsoMessage { get; set; }
        public DateTime? Insertdate { get; set; }
    }
}
