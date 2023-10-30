using System;
using System.Collections.Generic;

namespace TmsWebAPI.Models.VTermModel
{
    public class VTermModel
    {
        public VTermModel()
        {
            TerminalAcquirerModels = new List<TerminalAcquirerModel>();
        }
        public string RFU { get; set; }
        public string BATCHNO { get; set; }
        public string STAN { get; set; }
        public string EMAIL { get; set; }
        public string POST_CODE { get; set; }
        public DateTime? LAST_EOD_DATE { get; set; }


        public IList<TerminalAcquirerModel> TerminalAcquirerModels { get; set; }

    }

    public class VTermModelStatus
    {
        public VTermModelStatus()
        {
            TerminalAcquirerModels = new List<TerminalAcquirerModel>();
        }
        public string RFU { get; set; }
        public string BATCHNO { get; set; }
        public string STAN { get; set; }
        public string EMAIL { get; set; }
        public string POST_CODE { get; set; }
        public DateTime? LAST_EOD_DATE { get; set; }
        public string STATUS { get; set; }
        public IList<TerminalAcquirerModel> TerminalAcquirerModels { get; set; }

    }
}