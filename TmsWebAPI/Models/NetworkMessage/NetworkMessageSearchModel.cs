using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.NetworkMessage
{
    public class NetworkMessageSearchModel
    {
        public NetworkMessageSearchModel()
        {
            TERMINAL_CODE_LIST = new List<SelectListItem>();
            RESPONSE_CODE_LIST = new List<SelectListItem>();
        }

        [DisplayName("MTI")]
        public string MTI { get; set; }

        [DisplayName("Processing Code")]
        public string PROCESSING_CODE { get; set; }

        [DisplayName("Stan")]
        public string STAN { get; set; }

        [DisplayName("Ret Ref No")]
        public string RET_REFNO { get; set; }

        [DisplayName("Terminal Serial No")]
        public string TERMINAL_SERIALNO { get; set; }

        [DisplayName("Terminal Code")]
        public string TERMINAL_CODE { get; set; }

        public IList<SelectListItem> TERMINAL_CODE_LIST { get; set; }

        [DisplayName("Response Code")]
        public string RESPONSE_CODE { get; set; }

        public IList<SelectListItem> RESPONSE_CODE_LIST { get; set; }
    }
}