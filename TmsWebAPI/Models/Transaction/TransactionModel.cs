namespace TmsWebAPI.Models.Transaction
{
    public class TransactionModel
    {
        public string MerchantName { get; set; }
        public string Stan { get; set; }
        public string Batch { get; set; }
        public string Date { get; set; }
        public string InvoiceNumber { get; set; }
        public string PAN { get; set; }
        public string CardAppName { get; set; }
        public string Aid { get; set; }
        public string PinStatus { get; set; }
        public string AuthCode { get; set; }
        public string ResponseCode { get; set; }
        public string TxType { get; set; }
        public string TxResult { get; set; }
        public string Amount { get; set; }
        public string SwipeMode { get; set; }
        public string StreetName { get; set; }
        public string BuildingNo { get; set; }
        public string City { get; set; }
        public string PostCode { get; set; }
        public string TransactionAmount { get; set; }
        public string Curreny { get; set; }
        public string CardType { get; set; }
        public string Address { get; set; }

        public string DataField63 { get; set; }
    }
}