using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class IsoMessageF63Detail
    {
        [Key]
        public long F63DetailId { get; set; }
        public long IsoMessageId { get; set; }
        public string Tag { get; set; }
        public string Value { get; set; }
       
    }
}
