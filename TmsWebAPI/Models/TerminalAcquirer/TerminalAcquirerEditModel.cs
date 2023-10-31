using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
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

        public int? ACQUIRER_ID { get; set; }

        public IList<SelectListItem> ACQUIRER_LIST { get; set; }

        public string ACQUIRER_TERMINAL_CODE { get; set; }

        public string ACQUIRER_MERCHANT_NO { get; set; }

        public int? BRAND_SHARE { get; set; }

        public IList<SelectListItem> BRAND_SHARE_LIST { get; set; }

        public string RECEIPT_CODE { get; set; }

        public string MERCHANT_SLIP_NAME { get; set; }

        public string MERCHANT_SLIP_ADDRESS { get; set; }

        public string MERCHANT_CITY { get; set; }

        public string MERCHANT_PHONE { get; set; }

        public string POST_CODE { get; set; }

        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }
        
        public string TCC { get; set; }

        public string TERMINAL_SUPPORT_PHONE { get; set; }

        public string TERMINAL_AUTORISATION_PHONE { get; set; }

        public string SOCIAL_SECURITY_NUMBER { get; set; }

        public string TAXNUMBER { get; set; }

        public string TAXOFFICE { get; set; }

        public string DEFAULT_CURRENCY { get; set; }

        public IList<SelectListItem> DEFAULT_CURRENCY_LIST { get; set; }

        public CommissionEditModel COMMISSION { get; set; }

        public IList<PermissionModel> PERMISSION_DATAS { get; set; }
    }
}