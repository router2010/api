using System;

namespace TmsWebAPI.Models.Log
{
    public class LogGridModel
    {
        public int NLOG_HISTORY_ID { get; set; }
        public DateTime DATE { get; set; }
        public string LEVEL { get; set; }
        public string MESSAGE { get; set; }
        public string MACHINE_NAME { get; set; }
    }
}
