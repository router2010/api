using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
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

        public string NAME { get; set; }

        public string AID_TERMINAL { get; set; }

        public string TERMINAL_TYPE { get; set; }

        public string TERMINAL_CAPABILITIES { get; set; }

        public string ADDITIONAL_TERMINAL_CAPABILITIES { get; set; }

        public string TERMINAL_COUNTRY_CODE { get; set; }

        public string TRANSACTION_CURRENCY_CODE { get; set; }

        public IList<SelectListItem> TRANSACTION_CURRENCY_CODE_LIST { get; set; }

        public string TRANSACTION_CURRENCY_EXPONENT { get; set; }

        public string THRESHOLD_VALUE_FOR_BIASED_RANDOM_SELECTION { get; set; }

        public string DDOL { get; set; }

        public string TDOL { get; set; }

        public string MAX_TARGET_PERC_USED_FOR_BIASED_RANDOM_SEL { get; set; }

        public string TARGET_PERC_USED_FOR_RANDOM_SELECTION { get; set; }

        public string TAC_DEFAULT { get; set; }

        public string TAC_DENIAL { get; set; }

        public string TAC_ONLINE { get; set; }

        public string TERMINAL_APPLICATION_VERSION_NUMBER { get; set; }

        public decimal? EMV_TERMINAL_FLOOR_LIMIT { get; set; }

        public string APPLICATION_SELECTION_INDICATOR { get; set; }
    }
}