using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Verisoft.Applications.BackOffice.Models.NetworkMessage
{
    public class NetworkMessageSearchModel
    {
        public NetworkMessageSearchModel()
        {
            TERMINAL_CODE_LIST = new List<SelectListItem>();
            RESPONSE_CODE_LIST = new List<SelectListItem>();
        }

        public string MTI { get; set; }

        public string PROCESSING_CODE { get; set; }

        public string STAN { get; set; }

        public string RET_REFNO { get; set; }

        public string TERMINAL_SERIALNO { get; set; }

        public string TERMINAL_CODE { get; set; }

        public IList<SelectListItem> TERMINAL_CODE_LIST { get; set; }

        public string RESPONSE_CODE { get; set; }

        public IList<SelectListItem> RESPONSE_CODE_LIST { get; set; }
    }
}