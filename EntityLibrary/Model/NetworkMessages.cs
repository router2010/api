using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class NetworkMessages
    {
        public long NetworkMessagesId { get; set; }
        public string Mti { get; set; }
        public string ProcessingCode { get; set; }
        public string Stan { get; set; }
        public string RetRefno { get; set; }
        public string TerminalSerialNo { get; set; }
        public string TerminalCode { get; set; }
        public DateTime Txdate { get; set; }
        public DateTime TxHostDate { get; set; }
        public DateTime TxUtcDate { get; set; }
        public string IsoMessage { get; set; }
        public string ResponseCode { get; set; }
        public string InternalResponseCode { get; set; }
        public string InternalErrorMessage { get; set; }
        public string ErrorMessage { get; set; }
        public string ApkVersion { get; set; }
        public DateTime? LastParameterDownload { get; set; }
    }
}
