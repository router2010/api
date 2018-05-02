using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Currency
{
    public class CurrencySearchModel : BaseModel
    {
        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Alphebitic Code")]
        public string ALPHABETICCODE { get; set; }

        [DisplayName("Numeric Code")]
        public string NUMERICCODE { get; set; }
    }
}