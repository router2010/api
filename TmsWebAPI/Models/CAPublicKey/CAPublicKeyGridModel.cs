namespace Verisoft.Applications.BackOffice.Models.CAPublicKey
{
    public class CAPublicKeyGridModel
    {
        public int CaPublicKeysId { get; set; }

        public string Name { get; set; }
        
        public string CapkRid { get; set; }

        public string CapkIndex { get; set; }

        public string CapkExponent { get; set; }

        public string STATUS { get; set; }
    }
}