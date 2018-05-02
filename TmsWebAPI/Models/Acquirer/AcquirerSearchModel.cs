using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Acquirer
{
    public class AcquirerSearchModel : BaseModel
    {
        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Display Name")]
        public string DISPLAY_NAME { get; set; }

        [DisplayName("Short Name")]
        public string SHORT_NAME { get; set; }

        [DisplayName("Code")]
        public string ACQUIRER_CODE { get; set; }
    }
}