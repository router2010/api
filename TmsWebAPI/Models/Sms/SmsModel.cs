namespace TmsWebAPI.Models.Sms
{
    public class SmsModel
    {
        public string terminalCode { get; set; }
        public string receiverGsm { get; set; }
        public string text { get; set; }
        public int deviceType { get; set; }
        public string stan { get; set; }
        public string batchNo { get; set; }
        public string authcode { get; set; }
        public string txDate { get; set; }
        public string txAmount { get; set; }
    }
}