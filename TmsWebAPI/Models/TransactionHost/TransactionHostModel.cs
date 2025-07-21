using System;

namespace TmsWebAPI.Models.TransactionHost
{
    public class TransactionHostModel
    {
        public int ID { get; set; }
        public string PARAM_IP { get; set; }
        public string PARAM_PORT { get; set; }
        public string FIRST_TRANSACTION_IP { get; set; }
        public string FIRST_TRANSACTION_PORT { get; set; }
        public string SECOND_TRANSACTION_IP { get; set; }
        public string SECOND_TRANSACTION_PORT { get; set; }
        public DateTime? INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
    }
}
