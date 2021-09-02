using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace TmsWebAPI.Models.Log
{
    public class LogSearchModel
    {
        public LogSearchModel()
        {
            LEVEL_LIST = new List<SelectListItem>();
        }

        public string MESSAGE { get; set; }

        public string LEVEL { get; set; }

        public IList<SelectListItem> LEVEL_LIST { get; set; }
    }
}