using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TmsWebAPI.Models.Issuer
{
    public class IssuerGridModel
    {
        public int ISSUER_ID { get; set; }

        public string NAME { get; set; }

        public string DISPLAY_NAME { get; set; }

        public string SHORT_NAME { get; set; }

        public string ISSUER_CODE { get; set; }

        public string STATUS { get; set; }
    }
}
