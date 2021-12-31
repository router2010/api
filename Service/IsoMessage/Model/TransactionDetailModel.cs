using System;
using Verisoft.EntityLibrary.Model;

namespace Verisoft.Modules.Services.IsoMessage.Model
{
    public class TransactionDetailModel
    {
        public string CARD_NO { get; set; }
        public string AMOUNT { get; set; }
        public string CURRENCY { get; set; }
        public string AUTH_NO { get; set; }
        public string INVOICE { get; set; }
        public string TIP_AMOUNT { get; set; }
        public string TRAN_DATE { get; set; }
        public string TRAN_TIME { get; set; }
        public string TXN_TYPE { get; set; }
        public string BATCH { get; set; }
        public string TRACE { get; set; }
        public string PROC_CODE { get; set; }
        public string CONVERTED_DATETIME => string.IsNullOrEmpty(TRAN_DATE) || string.IsNullOrEmpty(TRAN_TIME) ? null : DateTime.ParseExact(TRAN_DATE + TRAN_TIME, "yyyyMMddHHmmss", null).ToString("yyyy-MM-dd HH:mm:ss");
        public string CONVERTED_AMOUNT => string.IsNullOrEmpty(AMOUNT) ? null : (decimal.Parse(AMOUNT.Substring(0, 12)) / 100).ToString("#,##0.00").ToString();
        public string CONVERTED_CARD_NO => string.IsNullOrEmpty(CARD_NO) ? null : string.Format("**** {0}", CARD_NO.Substring(CARD_NO.Length - 4));
    }
}