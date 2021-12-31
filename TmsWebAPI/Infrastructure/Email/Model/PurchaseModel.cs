namespace TmsWebAPI.Infrastructure.Email.Model
{
    public class PurchaseModel
    {
        public string TransactionType { get; set; }
        public string MerchantName { get; set; }
        public string MerchantAddress { get; set; }
        public string MerchantCity { get; set; }
        public string TransactionDateTime { get; set; }
        public string TerminalCode { get; set; }
        public string ResponseMessage { get; set; }
        public string Amount { get; set; }
        public string TIPAmount { get; set; }
        public string Currency { get; set; }
        public string InvoiceNumber { get; set; }
        public string CardNumber { get; set; }
        public string CardType { get; set; }
        public string AID { get; set; }
        public string AuthCode { get; set; }
        public string ResponseCode { get; set; }
        public string Batch { get; set; }
        public string Stan { get; set; }
        public string Language { get; set; }
        public string CardReaderType { get; set; }
    }
}