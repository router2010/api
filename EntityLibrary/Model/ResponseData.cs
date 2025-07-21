using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class ResponseData
    {
        public int ResponseDataId { get; set; }
        public int? TerminalId { get; set; }
        public int TableTypeId { get; set; }
        public int Part { get; set; }
        public byte[] Data { get; set; }
        public int DataLenght { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public bool IS_NEW_CERTIFICATE { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant TableType { get; set; }
        public virtual Terminal Terminal { get; set; }
    }
}
