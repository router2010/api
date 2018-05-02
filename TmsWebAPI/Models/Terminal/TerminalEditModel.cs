using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Verisoft.Applications.BackOffice.Models.Commission;
using Verisoft.Applications.BackOffice.Models.ContactInfo;
using Verisoft.Applications.BackOffice.Models.Permission;
using Verisoft.Applications.BackOffice.Validator.Terminal;

namespace Verisoft.Applications.BackOffice.Models.Terminal
{
    [Validator(typeof(TerminalEditModelValidator))]
    public class TerminalEditModel : BaseModel
    {
        public TerminalEditModel()
        {
            MERCHANT_LIST = new List<SelectListItem>();
            COMMUNICATION_LIST = new List<SelectListItem>();
            MCG_LIST = new List<SelectListItem>();
            MCC_LIST = new List<SelectListItem>();
            MODEL_LIST = new List<SelectListItem>();
            //PAYMENT_DELAY_TYPE_LIST = new List<SelectListItem>();
            CONTACTINFO = new ContactInfoEditModel();
            COMMISSION = new CommissionEditModel();
            OPTION_DATAS = new List<PermissionModel>();
            //CONTACT_STATISTICS_STATUS_LIST = new List<SelectListItem>();
        }

        public int TERMINAL_ID { get; set; }

        [DisplayName("Terminal ID")]
        public string TERMINAL_CODE { get; set; }

        [DisplayName("Merchant")]
        public int? MERCHANT_ID { get; set; }

        public IList<SelectListItem> MERCHANT_LIST { get; set; }

        [DisplayName("Communication")]
        public int? COMMUNICATION_ID { get; set; }

        public IList<SelectListItem> COMMUNICATION_LIST { get; set; }

        [DisplayName("MCG")]
        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        [DisplayName("MCC")]
        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }

        [DisplayName("Store No")]
        public string STORE_NO { get; set; }

        [DisplayName("ECR No")]
        public string ECR_NO { get; set; }

        [DisplayName("Receipt Name")]
        public string SLIP_NAME { get; set; }

        [DisplayName("Campaign Slogan")]
        public string SLOGAN { get; set; }

        // 
        public string LOGO { get; set; }

        [DisplayName("Campaign Message")]
        public string MESSAGE { get; set; }

        [DisplayName("Between")]
        [UIHint("DateNullable")]
        public DateTime? STARTDATE { get; set; }

        [DisplayName("Between")]
        [UIHint("DateNullable")]
        public DateTime? ENDDATE { get; set; }

        [DisplayName("Terminal Model")]
        public int? MODEL_ID { get; set; }

        public IList<SelectListItem> MODEL_LIST { get; set; }

        [DisplayName("S/N")]
        public string SERIAL_NO { get; set; }

        //[DisplayName("Installation Date")]
        //[UIHint("DateNullable")]
        //public DateTime? INSTALLATION_DATE { get; set; }

        //[DisplayName("KSN")]
        //public string KSN { get; set; }

        //[DisplayName("TPK")]
        //public string TPK { get; set; }

        [DisplayName("Batch No")]
        public string BAT { get; set; }

        [DisplayName("Seq No")]
        public string SEQ { get; set; }

        [DisplayName("Min Amount")]
        //[UIHint("DecimalNullable")]
        public decimal? MIN_AMOUNT { get; set; }

        [DisplayName("Max Amount")]
        //[UIHint("DecimalNullable")]
        public decimal? MAX_AMOUNT { get; set; }

        //[DisplayName("Total Amt")]
        ////[UIHint("DecimalNullable")]
        //public decimal? TOTAL_AMOUNT { get; set; }

        //[DisplayName("Monthly Rent")]
        ////[UIHint("DecimalNullable")]
        //public decimal? MONTHLY_RENT { get; set; }

        //[DisplayName("Monthly Fee")]
        ////[UIHint("DecimalNullable")]
        //public decimal? MONTHLY_FEE { get; set; }

        //[DisplayName("Deposit")]
        ////[UIHint("DecimalNullable")]
        //public decimal? DEPOSIT { get; set; }

        [DisplayName("SALE")]
        public bool SALE { get; set; }

        //[DisplayName("CASHBACK")]
        //public bool CASHBACK { get; set; }

        [DisplayName("RETURN")]
        public bool RETURN { get; set; }

        //[DisplayName("MOTO")]
        //public bool MOTO { get; set; }

        [DisplayName("VOID")]
        public bool CANCEL { get; set; }

        //[DisplayName("AVS")]
        //public bool AVS { get; set; }

        //[DisplayName("TIP")]
        //public bool TIP { get; set; }

        //[DisplayName("PREAUTH")]
        //public bool PREAUTH { get; set; }

        //[DisplayName("PRECOMP")]
        //public bool PRECOMP { get; set; }

        //[DisplayName("DEBIT")]
        //public bool DEBIT { get; set; }

        //[DisplayName("CREDIT")]
        //public bool CREDIT { get; set; }

        //[DisplayName("PREPAID")]
        //public bool PREPAID { get; set; }

        //[DisplayName("GIFT")]
        //public bool GIFT { get; set; }

        //[DisplayName("BONUS")]
        //public bool BONUS { get; set; }

        //[DisplayName("INSTALL")]
        //public bool INSTALL { get; set; }

        //[DisplayName("PIN")]
        //public bool PIN { get; set; }

        //[DisplayName("CLESS")]
        //public bool CLESS { get; set; }

        //[DisplayName("TOPUP")]
        //public bool TOPUP { get; set; }

        //[DisplayName("TIP Range")]
        ////[UIHint("DecimalNullable")]
        //public decimal? TIP_RANGE_1 { get; set; }

        //[DisplayName("TIP Range")]
        ////[UIHint("DecimalNullable")]
        //public decimal? TIP_RANGE_2 { get; set; }

        //[DisplayName("TIP Range")]
        ////[UIHint("DecimalNullable")]
        //public decimal? TIP_RANGE_3 { get; set; }

        [DisplayName("Admin Password")]
        public string ADMIN_PASSWORD { get; set; }

        [DisplayName("Void Password")]
        public string PASSWORD_1 { get; set; }

        [DisplayName("Refund Password")]
        public string PASSWORD_2 { get; set; }

        [DisplayName("EOD Password")]
        public string PASSWORD_3 { get; set; }

        //[DisplayName("Payment Delay")]
        //[UIHint("Int32Nullable")]
        //public int? PAYMENT_DELAY_TYPE_ID { get; set; }

        //public IList<SelectListItem> PAYMENT_DELAY_TYPE_LIST { get; set; }

        //[UIHint("Int32Nullable")]
        //public int? PAYMENT_TYPE_VALUE { get; set; }
        
        //[DisplayName("A/C #")]
        //public string ACCOUNT_NUMBER { get; set; }

        public ContactInfoEditModel CONTACTINFO { get; set; }

        public CommissionEditModel COMMISSION { get; set; }

        public IList<PermissionModel> OPTION_DATAS { get; set; }

        public bool ISAVAIBLEACQUIRERS { get; set; }


        //[DisplayName("Max. Sending Count")]
        //[UIHint("Int32Nullable")]
        //public int? MAXIMUM_NUMBER_OF_TRIES_SENT { get; set; }

        //[DisplayName("Sending Period (Min.)")]
        //[UIHint("Int32Nullable")]
        //public int? DELIVERY_TRIAL_PERIOD { get; set; }

        //[DisplayName("Handshake Sending Period (Hour)")]
        //[UIHint("Int32Nullable")]
        //public int? SUBMISSION_PERIOD { get; set; }

        //[DisplayName("Contact Statistics Send")]
        //[UIHint("Int32Nullable")]
        //public int? CONTACT_STATISTICS_STATUS { get; set; }

        //public IList<SelectListItem> CONTACT_STATISTICS_STATUS_LIST { get; set; }

        //[DisplayName("Max. Contact Statistics Accumulation Count")]
        //[UIHint("Int32Nullable")]
        //public int? MAXIMUM_CONTACT_STATISTICS_INFORMATION_ACCUMULATION { get; set; }

        [DisplayName("Max. Transaction Count in Batch")]
        [UIHint("Int32Nullable")]
        public int? MAX_TRANSACTION_COUNT_IN_BATCH { get; set; }

        [DisplayName("Daily End Of Day")]
        public bool AUTOMATIC_EOD { get; set; }
        
        [DisplayName("Daily End Of Day Time")]
        [UIHint("TimeNullable")]
        public TimeSpan? AUTOMATIC_EOD_TIME { get; set; }

        [DisplayName("Daily End Of Day Handshake Try Count")]
        [UIHint("Int32Nullable")]
        public int? AUTO_EOD_MAX_HANDSHALE_TRY_COUNT { get; set; }

        [DisplayName("Daily End Of Day Handshake Period")]
        [UIHint("Int32Nullable")]
        public int? AUTO_EOD_MAX_HANDSHALE_PERIOD { get; set; }

        [DisplayName("Waiting Time After Manual End of Day")]
        [UIHint("Int32Nullable")]
        public int? WAITING_TIME_AFTER_MANUAL_EOD { get; set; }

        [DisplayName("TMK ID Prefix")]
        public string TMK_ID_PREFIX { get; set; }

        [DisplayName("TMK ID Seq")]
        public string TMK_ID_SEQ { get; set; }
    }
}