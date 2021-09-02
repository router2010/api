using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class NlogHistory
    {
        public int NlogHistoryId { get; set; }
        public string CallSite { get; set; }
        public DateTime Date { get; set; }
        public string Exception { get; set; }
        public string Level { get; set; }
        public string Logger { get; set; }
        public string MachineName { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public string Thread { get; set; }
        public string UserName { get; set; }
    }
}
