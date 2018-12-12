using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class IsoMessage
    {
        public int IsoMessageId { get; set; }
        public string Message { get; set; }
        public DateTime Insertdate { get; set; }
    }
}
