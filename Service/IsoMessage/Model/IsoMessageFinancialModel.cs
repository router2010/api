using System;
using System.Collections.Generic;
using System.Text;

namespace Verisoft.Modules.Services.IsoMessage.Model
{
    public class IsoMessageFinancialModel
    {
        public long ISO_MESSAGE_ID { get; set; }
        public string TERMINAL_ID { get; set; }
        public string SERIAL_NO { get; set; }
        public string VERSION { get; set; }
        public string MTI { get; set; }
        public string PROC_CODE { get; set; }
        public string PROC_CODE2 { get; set; }
        public string TXN_TYPE { get; set; }
        public string CARD_NO { get; set; }
        public string AMOUNT { get; set; }
        public string TIP_AMOUNT { get; set; }
        public string ENTRY_MODE { get; set; }
        public string CURRENCY { get; set; }
        public string AUTH_NO { get; set; }
        public string INVOICE { get; set; }
        public string RESP_CODE_HOST { get; set; }
        public string RESP_MSG_HOST { get; set; }
        public string RESP_CODE_DEV { get; set; }
        public string RESP_MSG_DEV { get; set; }
        public string TRAN_DATE { get; set; }
        public string TRAN_TIME { get; set; }
        public string BATCH { get; set; }
        public string TRACE { get; set; }
        public string CARD_BRAND { get; set; }
        public string TERMINAL_TOTALS { get; set; }
        public string HOST_TOTALS { get; set; }
        public string TIP_TOTALS { get; set; }
        public string BATCH_TRACK_ID { get; set; }
    }

    public class IsoMessageFinancialPagedList
    {
        public IsoMessageFinancialPagedList()
        {
            Data = new List<IsoMessageFinancialModel>();
        }
        public int TotalCount { get; set; }

        public IList<IsoMessageFinancialModel> Data { get; set; }
    }
}
