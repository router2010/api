using System.ComponentModel;
using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.Currency;

namespace Verisoft.Applications.BackOffice.Models.Currency
{
    [Validator(typeof(CurrencyEditModelValidator))]
    public class CurrencyEditModel : BaseModel
    {
        public int CURRENCY_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Alphabitic Code")]
        public string ALPHABETICCODE { get; set; }

        [DisplayName("Numeric Code")]
        public string NUMERICCODE { get; set; }

        [DisplayName("Minor Unit")]
        public string MINORUNIT { get; set; }

        public bool ISFUNDYESNO { get; set; }
    }
}