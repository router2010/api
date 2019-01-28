using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Application
    {
        /*test*/
        public int ApplicationId { get; set; }
        public string ApplicationVersion { get; set; }
        public string ApplicationVersionName { get; set; }
        public string ApplicationFilename { get; set; }
        public string ApplicationChecksum { get; set; }
        public int ApplicationFtpId { get; set; }
        public byte[] ApplicationData { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual Ftp ApplicationFtp { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
    }
}
