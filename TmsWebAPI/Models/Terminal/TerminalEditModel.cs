using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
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
            CONTACTINFO = new ContactInfoEditModel();
            COMMISSION = new CommissionEditModel();
            OPTION_DATAS = new List<PermissionModel>();
        }

        public int TERMINAL_ID { get; set; }

        public string TERMINAL_CODE { get; set; }

        public int? MERCHANT_ID { get; set; }

        public IList<SelectListItem> MERCHANT_LIST { get; set; }

        public int? COMMUNICATION_ID { get; set; }

        public IList<SelectListItem> COMMUNICATION_LIST { get; set; }

        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }

        public string STORE_NO { get; set; }

        public string ECR_NO { get; set; }

        public string SLIP_NAME { get; set; }

        public string SLOGAN { get; set; }

        public string LOGO { get; set; }

        public string MESSAGE { get; set; }

        public DateTime? STARTDATE { get; set; }

        public DateTime? ENDDATE { get; set; }

        public int? MODEL_ID { get; set; }

        public IList<SelectListItem> MODEL_LIST { get; set; }

        public string SERIAL_NO { get; set; }

        public string BAT { get; set; }

        public string SEQ { get; set; }

        public decimal? MIN_AMOUNT { get; set; }

        public decimal? MAX_AMOUNT { get; set; }

        public bool SALE { get; set; }

        public bool RETURN { get; set; }

        public bool CANCEL { get; set; }

        public string ADMIN_PASSWORD { get; set; }

        public string PASSWORD_1 { get; set; }

        public string PASSWORD_2 { get; set; }

        public string PASSWORD_3 { get; set; }

        public ContactInfoEditModel CONTACTINFO { get; set; }

        public CommissionEditModel COMMISSION { get; set; }

        public IList<PermissionModel> OPTION_DATAS { get; set; }

        public bool ISAVAIBLEACQUIRERS { get; set; }

        public int? MAX_TRANSACTION_COUNT_IN_BATCH { get; set; }

        public bool AUTOMATIC_EOD { get; set; }

        public TimeSpan? AUTOMATIC_EOD_TIME { get; set; }

        public int? AUTO_EOD_MAX_HANDSHALE_TRY_COUNT { get; set; }

        public int? AUTO_EOD_MAX_HANDSHALE_PERIOD { get; set; }

        public int? WAITING_TIME_AFTER_MANUAL_EOD { get; set; }

        public string TMK_ID_PREFIX { get; set; }

        public string TMK_ID_SEQ { get; set; }
    }
}