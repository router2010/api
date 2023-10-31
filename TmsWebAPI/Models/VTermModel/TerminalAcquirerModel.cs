namespace TmsWebAPI.Models.VTermModel
{
    public class TerminalAcquirerModel
    {
        public int TERMINAL_ACQUIRER_MAP_ID { get; set; }
        public int ACQUIRER_ID { get; set; }
        public string ACQUIRER_NAME { get; set; }
        public string ACQUIRER_TERMINAL_CODE { get; set; }
        public string ACQUIRER_MERCHANT_NO { get; set; }   //1
        public int BRAND_SHARE { get; set; }
        public string ACQUIRER_SHORT_NAME { get; set; }      //2  
        public string RECEIPT_CODE { get; set; }
        public string MERCHANT_SLIP_NAME { get; set; }
        public string MERCHANT_SLIP_ADDRESS { get; set; }
        public string MERCHANT_CITY { get; set; }
        public string MERCHANT_PHONE { get; set; }       //3
        public string POST_CODE { get; set; }
        public string MCC { get; set; }
        public string TCC { get; set; }                     //4
        public string TERMINAL_SUPPORT_PHONE { get; set; }
        public string TERMINAL_AUTORISATION_PHONE { get; set; }
        public string SSN { get; set; }
        public string TAX_NUMBER { get; set; }
        public string TAX_OFFICE { get; set; }
        public string RFU { get; set; }
        public decimal? DOKTOR_POS_KDV_ORANI { get; set; }            //5
        public decimal? DOKTOR_POS_STOPAJ_ORANI { get; set; }
        public decimal? OFFLINE_SURCHARGE_ORANI { get; set; }
        public string DEFAULT_CURRENCY { get; set; }

    }
}
