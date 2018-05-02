using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.CAPublicKey
{
    public class CAPublicKeySearchModel : BaseModel
    {
        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("RID")]
        public string CAPK_RID { get; set; }

        [DisplayName("Key Index")]
        public string CAPK_INDEX { get; set; }

        [DisplayName("Exponent")]
        public string CAPK_EXPONENT { get; set; }
    }
}