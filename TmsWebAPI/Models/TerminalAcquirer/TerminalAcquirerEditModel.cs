using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;
using Verisoft.Applications.BackOffice.Models.Commission;
using Verisoft.Applications.BackOffice.Models.Permission;
using Verisoft.Applications.BackOffice.Validator.TerminalAcquirer;

namespace Verisoft.Applications.BackOffice.Models.TerminalAcquirer
{
    [Validator(typeof(TerminalAcquirerEditModelValidator))]
    public class TerminalAcquirerEditModel : BaseModel
    {
        public TerminalAcquirerEditModel()
        {
            ACQUIRER_LIST = new List<SelectListItem>();
            BRAND_SHARE_LIST = new List<SelectListItem>();
            MCG_LIST = new List<SelectListItem>();
            MCC_LIST = new List<SelectListItem>();
            DEFAULT_CURRENCY_LIST = new List<SelectListItem>();
            COMMISSION = new CommissionEditModel();
            PERMISSION_DATAS = new List<PermissionModel>();
        }

        public int TERMINAL_ACQUIRER_MAP_ID { get; set; }

        public int? TERMINAL_ID { get; set; }

        [DisplayName("Acquirer")]
        public int? ACQUIRER_ID { get; set; }

        public IList<SelectListItem> ACQUIRER_LIST { get; set; }

        [DisplayName("Terminal ID")]
        public string ACQUIRER_TERMINAL_CODE { get; set; }

        [DisplayName("Merchant No")]
        public string ACQUIRER_MERCHANT_NO { get; set; }

        [DisplayName("Brand")]
        public int? BRAND_SHARE { get; set; }

        public IList<SelectListItem> BRAND_SHARE_LIST { get; set; }

        [DisplayName("Receipt Code")]
        public string RECEIPT_CODE { get; set; }

        [DisplayName("Slip Name")]
        public string MERCHANT_SLIP_NAME { get; set; }

        [DisplayName("Slip Address")]
        public string MERCHANT_SLIP_ADDRESS { get; set; }

        [DisplayName("City")]
        public string MERCHANT_CITY { get; set; }

        [DisplayName("Merchant Phone")]
        public string MERCHANT_PHONE { get; set; }

        [DisplayName("MCG")]
        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        [DisplayName("MCC")]
        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }

        [DisplayName("TXN Category")]
        public string TCC { get; set; }

        [DisplayName("Support Phone")]
        public string TERMINAL_SUPPORT_PHONE { get; set; }

        [DisplayName("Autorisation Phone")]
        public string TERMINAL_AUTORISATION_PHONE { get; set; }

        [DisplayName("ID No")]
        public string SOCIAL_SECURITY_NUMBER { get; set; }

        [DisplayName("Tax Number")]
        public string TAXNUMBER { get; set; }

        [DisplayName("Tax Office")]
        public string TAXOFFICE { get; set; }

        [DisplayName("Currency")]
        public string DEFAULT_CURRENCY { get; set; }

        public IList<SelectListItem> DEFAULT_CURRENCY_LIST { get; set; }

        public CommissionEditModel COMMISSION { get; set; }

        public IList<PermissionModel> PERMISSION_DATAS { get; set; }
    }
}