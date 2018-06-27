using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Terminal
{
    public class TerminalSearchModel : BaseModel
    {
        //public TerminalSearchModel()
        //{
        //    MERCHANT_LIST = new List<SelectListItem>();
        //}

        [DisplayName("Terminal Code")]
        public string TERMINAL_CODE { get; set; }

        [DisplayName("S/N")]
        public string SERIAL_NO { get; set; }

        [DisplayName("Merchant")]
        public int? MERCHANT_ID { get; set; }

       // public IList<SelectListItem> MERCHANT_LIST { get; set; }

        [DisplayName("Store No")]
        public string STORE_NO { get; set; }

        [DisplayName("ECR No")]
        public string ECR_NO { get; set; }
    }
}