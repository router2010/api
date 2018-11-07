using System.Collections.Generic;

namespace TmsWebAPI.Models.Transaction
{
    public class EODModel
    {
        public EODModel()
        {
            EodDatas = new List<EODData>();
        }

        public string receiverEmailAddress { get; set; }

        public string MerchantName { get; set; }

        public string TxDate { get; set; }

        public string Stan { get; set; }

        public string Batch { get; set; }

        public string TerminalId { get; set; }

        public int TxType { get; set; }

        public string Title { get; set; } 

        public IList<EODData> EodDatas { get; set; }

        public EODData TerminalTotal { get; set; }

        public EODData HostTotal { get; set; }

        public string DataField63 { get; set; }
    }

    public class EODData
    {
        public int SaleCount { get; set; }
        public string SaleAmount { get; set; }

        public int VoidCount { get; set; }
        public string VoidAmount { get; set; }

        public int RefundCount { get; set; }
        public string RefundAmount { get; set; }

        public int TotalCount { get; set; }

        public string CardTypeName { get; set; }
    }
}
