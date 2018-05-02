using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Verisoft.Applications.BackOffice.Models.Commission;
using Verisoft.Applications.BackOffice.Models.ContactInfo;
using Verisoft.Applications.BackOffice.Validator.Merchant;

namespace Verisoft.Applications.BackOffice.Models.Merchant
{
    [Validator(typeof(MerchantEditModelValidator))]
    public class MerchantEditModel : BaseModel
    {
        public MerchantEditModel()
        {
            PAYMENT_DELAY_TYPE_LIST = new List<SelectListItem>();
            MCG_LIST = new List<SelectListItem>();
            MCC_LIST = new List<SelectListItem>();
            CONTACTINFO = new ContactInfoEditModel();
            COMMISSION = new CommissionEditModel();
        }

        public int MERCHANT_ID { get; set; }

        [DisplayName("Merchant ID")]
        public string MERCHANT_CODE { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("DBA")]
        public string DBA { get; set; }

        [DisplayName("MCG")]
        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        [DisplayName("MCC")]
        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }

        [DisplayName("Campaign Slogan")]
        public string SLOGAN { get; set; }

        [DisplayName("Campaign Message")]
        public string MESSAGE { get; set; }

        [DisplayName("Between")]
        [UIHint("DateNullable")]
        public DateTime? STARTDATE { get; set; }
        [UIHint("DateNullable")]
        public DateTime? ENDDATE { get; set; }

        [DisplayName("Else")]
        public string OTHER_MESSAGE { get; set; }

        [DisplayName("Payment Delay")]
        public int? PAYMENT_DELAY_TYPE_ID { get; set; }

        public IList<SelectListItem> PAYMENT_DELAY_TYPE_LIST { get; set; }

        [UIHint("Int32Nullable")]
        public int? PAYMENT_TYPE_VALUE { get; set; }

        [DisplayName("A/C #")]
        public string ACCOUNT_NUMBER { get; set; }

        public ContactInfoEditModel CONTACTINFO { get; set; }

        public CommissionEditModel COMMISSION { get; set; }
    }
}