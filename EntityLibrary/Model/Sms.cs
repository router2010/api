
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Sms
    {
        public Sms()
        {
            
        }

        [Key]
        public int SMS_ID { get; set; }
        public int SMSSENDER_ID { get; set; }
        public int DEVICE_TYPE { get; set; }
        public int TERMINAL_ID { get; set; }
        public int PRIORITY { get; set; }
        public string RECEIVER_GSM { get; set; }
        public string TEXT { get; set; }
        public string TRACE_NO { get; set; }
        public int STATUS { get; set; }
        public string SENDSERVICE { get; set; }
        public System.DateTime? SENDDATE { get; set; }
        public string RESULT { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public string STAN { get; set; }
        public string BATCH_NO { get; set; }
        public string AUTHCODE { get; set; }
        public string TX_DATE { get; set; }
        public string TX_AMOUNT { get; set; }
        public Terminal Terminal { get; set; }
    }
}