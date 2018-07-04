using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model

{
    public partial class ResponseCodes
    {
        public int ResponseCodeId { get; set; }
        public string ResponseCode { get; set; }
        public string InternalResponseCode { get; set; }
        public string InternalErrorMessage { get; set; }
    }
}
