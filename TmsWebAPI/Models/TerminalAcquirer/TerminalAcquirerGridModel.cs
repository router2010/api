namespace Verisoft.Applications.BackOffice.Models.TerminalAcquirer
{
    public class TerminalAcquirerGridModel
    {
        public int TerminalAcquirerMapId { get; set; }
        public string ACQUIRER_NAME { get; set; }

        public string AcquirerTerminalCode { get; set; }

        public string AcquirerMerchantNo { get; set; }

        public string MerchantSlipName { get; set; }

        public string MerchantCity { get; set; }

        public string MerchantPhone { get; set; }

        public string STATUS { get; set; }
    }
}