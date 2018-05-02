using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Verisoft.Applications.BackOffice.Validator.EmvProfile;

namespace Verisoft.Applications.BackOffice.Models.EmvProfile
{
    [Validator(typeof(EmvProfileEditModelValidator))]
    public class EmvProfileEditModel : BaseModel
    {
        public EmvProfileEditModel()
        {
            TRANSACTION_CURRENCY_CODE_LIST = new List<SelectListItem>();
        }

        public int EMV_PROFILE_ID { get; set; }

        [DisplayName("EMV Profile Name")]
        public string NAME { get; set; }

        [DisplayName("AID Terminal")]
        public string AID_TERMINAL { get; set; }

        [DisplayName("Terminal Type")]
        public string TERMINAL_TYPE { get; set; }

        [DisplayName("Terminal Capabilities")]
        public string TERMINAL_CAPABILITIES { get; set; }

        [DisplayName("Additional Terminal Capabilities")]
        public string ADDITIONAL_TERMINAL_CAPABILITIES { get; set; }

        [DisplayName("Terminal Country Code")]
        public string TERMINAL_COUNTRY_CODE { get; set; }

        [DisplayName("Transaction Currency Code")]
        public string TRANSACTION_CURRENCY_CODE { get; set; }

        public IList<SelectListItem> TRANSACTION_CURRENCY_CODE_LIST { get; set; }

        [DisplayName("Transaction Currency Exponent")]
        public string TRANSACTION_CURRENCY_EXPONENT { get; set; }

        [DisplayName("Threshold Value for Biased random Selection")]
        public string THRESHOLD_VALUE_FOR_BIASED_RANDOM_SELECTION { get; set; }

        [DisplayName("DDOL")]
        public string DDOL { get; set; }

        [DisplayName("TDOL")]
        public string TDOL { get; set; }

        [DisplayName("Max Target Perc. Used for Biased Random Sel.")]
        public string MAX_TARGET_PERC_USED_FOR_BIASED_RANDOM_SEL { get; set; }

        [DisplayName("Target Perc. Used for Random Selection")]
        public string TARGET_PERC_USED_FOR_RANDOM_SELECTION { get; set; }

        [DisplayName("TAC - Default")]
        public string TAC_DEFAULT { get; set; }

        [DisplayName("TAC - Denial")]
        public string TAC_DENIAL { get; set; }

        [DisplayName("TAC - Online")]
        public string TAC_ONLINE { get; set; }

        [DisplayName("Terminal Application Version Number")]
        public string TERMINAL_APPLICATION_VERSION_NUMBER { get; set; }

        [DisplayName("EMV Terminal Floor Limit")]
        [UIHint("DecimalNullable")]
        public decimal? EMV_TERMINAL_FLOOR_LIMIT { get; set; }

        [DisplayName("Application Selection Indicator")]
        public string APPLICATION_SELECTION_INDICATOR { get; set; }
    }
}