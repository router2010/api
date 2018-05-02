using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Bins
{
    public class BinSearchModel : BaseModel
    {
        public BinSearchModel()
        {
            ISSUER_LIST = new List<SelectListItem>();
            ACQUIRER_LIST = new List<SelectListItem>();
            BRAND_LIST = new List<SelectListItem>();
            SHARED_BRAND_LIST = new List<SelectListItem>();
            CARD_TYPE_LIST = new List<SelectListItem>();
        }

        [DisplayName("Issuer")]
        public int? ISSUER_ID { get; set; }

        public IList<SelectListItem> ISSUER_LIST { get; set; }

        [DisplayName("Acquirer")]
        public int? ACQUIRER_ID { get; set; }

        public IList<SelectListItem> ACQUIRER_LIST { get; set; }

        [DisplayName("Brand")]
        public int? BRAND_ID { get; set; }

        public IList<SelectListItem> BRAND_LIST { get; set; }

        [DisplayName("Shared Brand")]
        public int? SHARED_BRAND_ID { get; set; }

        public IList<SelectListItem> SHARED_BRAND_LIST { get; set; }

        [DisplayName("Product Type")]
        public int? CARD_TYPE_ID { get; set; }

        public IList<SelectListItem> CARD_TYPE_LIST { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("BIN")]
        public string BIN_NUMBER { get; set; }
    }
}