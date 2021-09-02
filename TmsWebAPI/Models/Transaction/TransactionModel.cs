namespace TmsWebAPI.Models.Transaction
{
    public class TransactionModel
    {
        public string Stan { get; set; }
        public string Batch { get; set; }
        public string InvoiceNumber { get; set; }
        public string PAN { get; set; }
        public string Aid { get; set; }
        public string AuthCode { get; set; }
        public string ResponseCode { get; set; }
        public string TxResult { get; set; }
        public string Amount { get; set; }
        public string SwipeMode { get; set; }
        public string CardType { get; set; }

        public string DataField63 { get; set; }
    }
}