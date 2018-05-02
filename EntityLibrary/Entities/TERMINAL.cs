using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class TERMINAL
    {
        public TERMINAL()
        {
            this.RESPONSE_DATA = new HashSet<RESPONSE_DATA>();
            this.TERMINAL_ACQUIRER_MAP = new HashSet<TERMINAL_ACQUIRER_MAP>();
        }
        [Key]
        public int TERMINAL_ID { get; set; }
        public string TERMINAL_CODE { get; set; }
        public int MERCHANT_ID { get; set; }
        public int COMMUNICATION_ID { get; set; }
        public int MCG { get; set; }
        public string MCC { get; set; }
        public string STORE_NO { get; set; }
        public string ECR_NO { get; set; }
        public string SLIP_NAME { get; set; }
        public string SLOGAN { get; set; }
        public string LOGO { get; set; }
        public string MESSAGE { get; set; }
        public DateTime? STARTDATE { get; set; }
        public DateTime? ENDDATE { get; set; }
        public int MODEL_ID { get; set; }
        public string SERIAL_NO { get; set; }
        public DateTime? INSTALLATION_DATE { get; set; }
        public string KSN { get; set; }
        public string TPK { get; set; }
        public string BAT { get; set; }
        public string SEQ { get; set; }
        public string STAN { get; set; }
        public decimal? MIN_AMOUNT { get; set; }
        public decimal? MAX_AMOUNT { get; set; }
        public decimal? TOTAL_AMOUNT { get; set; }
        public decimal? MONTHLY_RENT { get; set; }
        public decimal? MONTHLY_FEE { get; set; }
        public decimal? DEPOSIT { get; set; }
        public bool SALE { get; set; }
        public bool CASHBACK { get; set; }
        public bool RETURN { get; set; }
        public bool MOTO { get; set; }
        public bool CANCEL { get; set; }
        public bool AVS { get; set; }
        public bool TIP { get; set; }
        public bool PREAUTH { get; set; }
        public bool PRECOMP { get; set; }
        public bool DEBIT { get; set; }
        public bool CREDIT { get; set; }
        public bool PREPAID { get; set; }
        public bool GIFT { get; set; }
        public bool BONUS { get; set; }
        public bool INSTALL { get; set; }
        public bool PIN { get; set; }
        public bool CLESS { get; set; }
        public bool TOPUP { get; set; }
        public decimal? TIP_RANGE_1 { get; set; }
        public decimal? TIP_RANGE_2 { get; set; }
        public decimal? TIP_RANGE_3 { get; set; }
        public string ADMIN_PASSWORD { get; set; }
        public string PASSWORD_1 { get; set; }
        public string PASSWORD_2 { get; set; }
        public string PASSWORD_3 { get; set; }
        public int PAYMENT_DELAY_TYPE_ID { get; set; }
        public short? PAYMENT_TYPE_VALUE { get; set; }
        public string ACCOUNT_NUMBER { get; set; }
        public int? MAXIMUM_NUMBER_OF_TRIES_SENT { get; set; }
        public int? DELIVERY_TRIAL_PERIOD { get; set; }
        public int? SUBMISSION_PERIOD { get; set; }
        public int? CONTACT_STATISTICS_STATUS { get; set; }
        public int? MAXIMUM_CONTACT_STATISTICS_INFORMATION_ACCUMULATION { get; set; }
        public int? MAX_TRANSACTION_COUNT_IN_BATCH { get; set; }
        public bool AUTOMATIC_EOD { get; set; }
        public TimeSpan? AUTOMATIC_EOD_TIME { get; set; }
        public int? AUTO_EOD_MAX_HANDSHALE_TRY_COUNT { get; set; }
        public int? AUTO_EOD_MAX_HANDSHALE_PERIOD { get; set; }
        public int? WAITING_TIME_AFTER_MANUAL_EOD { get; set; }
        public string TMK_ID_PREFIX { get; set; }
        public string TMK_ID_SEQ { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }



        public virtual COMMUNICATION COMMUNICATION { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
        public virtual CONSTANT CONSTANT1 { get; set; }
        public virtual CONSTANT CONSTANT2 { get; set; }
        public virtual MERCHANT MERCHANT { get; set; }
        public virtual MERCHANT_CATEGORY_GROUP MERCHANT_CATEGORY_GROUP { get; set; }
        public virtual ICollection<RESPONSE_DATA> RESPONSE_DATA { get; set; }
        public virtual ICollection<TERMINAL_ACQUIRER_MAP> TERMINAL_ACQUIRER_MAP { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
    }
}
