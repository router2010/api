using System;

namespace CommonTypes.Response
{
    public class ServicePrimitiveResponse
    {
        public string ResponseCode { get; set; }
        public string EntityPrimaryKey { get; set; }
        public Exception InnerException { get; set; }
    }
}
