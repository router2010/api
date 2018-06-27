using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TmsWebAPI.Models.Issuer
{
    public class IssuerGridModel
    {
        public int IssuerId { get; set; }

        public string Name { get; set; }

        public string DisplayName { get; set; }

        public string ShortName { get; set; }

        public string IssuerCode { get; set; }

        public string STATUS { get; set; }
    }
}
