using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models
{
    public abstract class BaseModel
    {
        protected BaseModel()
        {
            STATUS_LIST = new List<SelectListItem>();
        }

        [DisplayName("Status")]
        public int? STATUS { get; set; }

        public IList<SelectListItem> STATUS_LIST { get; set; }
    }
}