using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Verisoft.Applications.BackOffice.Models;

namespace TmsWebAPI.Models.Issuer
{
    public class IssuerSearchModel: BaseModel
    {
        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Display Name")]
        public string DISPLAY_NAME { get; set; }

        [DisplayName("Short Name")]
        public string SHORT_NAME { get; set; }

        [DisplayName("Code")]
        public string ISSUER_CODE { get; set; }

    }
}
