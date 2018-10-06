using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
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

        public string MERCHANT_CODE { get; set; }

        public string NAME { get; set; }

        public string DBA { get; set; }

        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }

        public string SLOGAN { get; set; }

        public string MESSAGE { get; set; }

        public DateTime? STARTDATE { get; set; }

        public DateTime? ENDDATE { get; set; }

        public string OTHER_MESSAGE { get; set; }

        public int? PAYMENT_DELAY_TYPE_ID { get; set; }

        public IList<SelectListItem> PAYMENT_DELAY_TYPE_LIST { get; set; }

        public int? PAYMENT_TYPE_VALUE { get; set; }

        public string ACCOUNT_NUMBER { get; set; }

        public ContactInfoEditModel CONTACTINFO { get; set; }

        public CommissionEditModel COMMISSION { get; set; }
    }
}