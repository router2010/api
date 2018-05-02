using FluentValidation.Attributes;
using System.ComponentModel;
using Verisoft.Applications.BackOffice.Validator.CAPublicKey;

namespace Verisoft.Applications.BackOffice.Models.CAPublicKey
{
    [Validator(typeof(CAPublicKeyEditModelValidator))]
    public class CAPublicKeyEditModel : BaseModel
    {
        public int CA_PUBLIC_KEYS_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("RID")]
        public string CAPK_RID { get; set; }

        [DisplayName("Key Index")]
        public string CAPK_INDEX { get; set; }

        [DisplayName("Key Algorithm Indicator")]
        public string CAPK_ALGORITHM_INDICATOR { get; set; }

        [DisplayName("Modulus")]
        public string CAPK_MODULUS { get; set; }

        [DisplayName("Exponent")]
        public string CAPK_EXPONENT { get; set; }

        [DisplayName("Hash Value(Checksum)")]
        public string CAPK_CHECKSUM { get; set; }

        [DisplayName("Hash Algorithm Indicator")]
        public string CAPK_HASH_ALGORITHM_INDICATOR { get; set; }
    }
}