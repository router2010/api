using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verisoft.EntityLibrary;

namespace EntityLibrary
{
    public partial class TERMINAL_ACQUIRER_MAP
    {
        [Key]
        public int TERMINAL_ACQUIRER_MAP_ID { get; set; }
        public int TERMINAL_ID { get; set; }
        public int ACQUIRER_ID { get; set; }
        public string ACQUIRER_TERMINAL_CODE { get; set; }
        public string ACQUIRER_MERCHANT_NO { get; set; }
        public int BRAND_SHARE { get; set; }
        public string RECEIPT_CODE { get; set; }
        public string MERCHANT_SLIP_NAME { get; set; }
        public string MERCHANT_SLIP_ADDRESS { get; set; }
        public string MERCHANT_CITY { get; set; }
        public string MERCHANT_PHONE { get; set; }
        public int MCG { get; set; }
        public string MCC { get; set; }
        public string TCC { get; set; }
        public string TERMINAL_SUPPORT_PHONE { get; set; }
        public string TERMINAL_AUTORISATION_PHONE { get; set; }
        public string SOCIAL_SECURITY_NUMBER { get; set; }
        public string TAXNUMBER { get; set; }
        public string TAXOFFICE { get; set; }
        public string RFU { get; set; }
        public decimal? DOKTOR_POS_KDV_ORANI { get; set; }
        public decimal? DOKTOR_POS_STOPAJ_ORANI { get; set; }
        public decimal? OFFLINE_SURCHARGE_ORANI { get; set; }
        public string DEFAULT_CURRENCY { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int? STATUS { get; set; }


        public virtual ACQUIRER ACQUIRER { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
        public virtual CONSTANT CONSTANT1 { get; set; }
        public virtual MERCHANT_CATEGORY_GROUP MERCHANT_CATEGORY_GROUP { get; set; }
        public virtual TERMINAL TERMINAL { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
    }
}
