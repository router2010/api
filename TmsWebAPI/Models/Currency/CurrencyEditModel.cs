using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.Currency;

namespace Verisoft.Applications.BackOffice.Models.Currency
{
    [Validator(typeof(CurrencyEditModelValidator))]
    public class CurrencyEditModel : BaseModel
    {
        public int CURRENCY_ID { get; set; }

        public string NAME { get; set; }

        public string ALPHABETICCODE { get; set; }

        public string NUMERICCODE { get; set; }

        public string MINORUNIT { get; set; }

        public bool ISFUNDYESNO { get; set; }
    }
}