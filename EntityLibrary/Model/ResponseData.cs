using System;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class ResponseData
    {
        [Key]
        public int ResponseDataId { get; set; }
        public int? TerminalId { get; set; }
        public int TableTypeId { get; set; }
        public int Part { get; set; }

        [Required]
        public byte[] Data { get; set; }
        public int DataLenght { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant TableType { get; set; }
        public Terminal Terminal { get; set; }
    }
}
