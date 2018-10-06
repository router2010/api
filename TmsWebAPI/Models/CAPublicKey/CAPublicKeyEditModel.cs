using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.CAPublicKey;

namespace Verisoft.Applications.BackOffice.Models.CAPublicKey
{
    [Validator(typeof(CAPublicKeyEditModelValidator))]
    public class CAPublicKeyEditModel : BaseModel
    {
        public int CA_PUBLIC_KEYS_ID { get; set; }

        public string NAME { get; set; }

        public string CAPK_RID { get; set; }

        public string CAPK_INDEX { get; set; }

        public string CAPK_ALGORITHM_INDICATOR { get; set; }

        public string CAPK_MODULUS { get; set; }

        public string CAPK_EXPONENT { get; set; }

        public string CAPK_CHECKSUM { get; set; }

        public string CAPK_HASH_ALGORITHM_INDICATOR { get; set; }
    }
}