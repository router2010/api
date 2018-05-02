namespace Verisoft.Applications.BackOffice.Models.CAPublicKey
{
    public class CAPublicKeyGridModel
    {
        public int CA_PUBLIC_KEYS_ID { get; set; }

        public string NAME { get; set; }
        
        public string CAPK_RID { get; set; }

        public string CAPK_INDEX { get; set; }

        public string CAPK_EXPONENT { get; set; }

        public string STATUS { get; set; }
    }
}