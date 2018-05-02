using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Merchant
{
    public class MerchantSearchModel : BaseModel
    {
        public MerchantSearchModel()
        {
            MCG_LIST = new List<SelectListItem>();
            MCC_LIST = new List<SelectListItem>();
        }

        [DisplayName("Merchant ID")]
        public string MERCHANT_CODE { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("DBA")]
        public string DBA { get; set; }

        [DisplayName("MCG")]
        public int? MCG { get; set; }

        public IList<SelectListItem> MCG_LIST { get; set; }

        [DisplayName("MCC")]
        public string MCC { get; set; }

        public IList<SelectListItem> MCC_LIST { get; set; }
    }
}