using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace TmsWebAPI.Models.Log
{
    public class LogSearchModel
    {
        public LogSearchModel()
        {
            LEVEL_LIST = new List<SelectListItem>();
        }

        [DisplayName("Message")]
        public string MESSAGE { get; set; }

        [DisplayName("Level")]
        public string LEVEL { get; set; }

        public IList<SelectListItem> LEVEL_LIST { get; set; }
    }
}
