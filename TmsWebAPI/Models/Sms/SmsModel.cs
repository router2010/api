namespace TmsWebAPI.Models.Sms
{
    public class SmsModel
    {
        public string receiverGsm { get; set; }   
        public string stan { get; set; }
        public string batchNo { get; set; }
        public string authcode { get; set; }
        public string ResponseCode { get; set; }
        public string txDate { get; set; }
        public string txAmount { get; set; }

        public string pan { get; set; } 

        public string DataField63 { get; set; }
    }
}