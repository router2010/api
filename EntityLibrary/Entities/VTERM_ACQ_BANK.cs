using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class VTERM_ACQ_BANK
    {
        [Key]
        public int TERMINAL_ID { get; set; }
        public int ACQ_ISS_BANK_ID { get; set; }
        public string ACQ_ISS_BANK_NAME { get; set; }
        public string ACQ_TERM_ID { get; set; }
        public string ACQ_MERCHANT_NO { get; set; }
        public int? BRAND_SHARE { get; set; }
        public string ACQ_NAME_TO_SHOW { get; set; }
        public string ACQ_RECEIPT_CODE { get; set; }
        public string ACQ_RECEIPT_NAME { get; set; }
        public string ACQ_RECEIPT_ADDRES { get; set; }
        public string ACQ_CITY { get; set; }
        public string ACQ_PHONE { get; set; }
        public string ACQ_MCC { get; set; }
        public string ACQ_TCC { get; set; }
        public string ACQ_POS_SUPPORT_TEL { get; set; }
        public string ACQ_POS_AUTHORIZATION_TEL { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual ACQ_ISS_BANK ACQ_ISS_BANK { get; set; }
    }
}
