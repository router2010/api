using System;

namespace Verisoft.Applications.BackOffice.Models.Home
{
    public class NetworkMessageStaticGridModel
    {
        public long NETWORK_MESSAGES_ID { get; set; }

        public string MTI { get; set; }

        public string PROCESSING_CODE { get; set; }
        public string STAN { get; set; }

        public string RET_REFNO { get; set; }

        public string TERMINAL_SERIAL_NO { get; set; }

        public string TERMINAL_CODE { get; set; }

        public DateTime TXDATE { get; set; }

        public DateTime TX_HOST_DATE { get; set; }

        public DateTime TX_UTC_DATE { get; set; }

        public string RESPONSE_CODE { get; set; }

        public string INTERNAL_RESPONSE_CODE { get; set; }

        public string INTERNAL_ERROR_MESSAGE { get; set; }
    }
}