using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class VEMV
    {
        public VEMV()
        {
           // this.VTERM = new HashSet<VTERM>();
        }
        [Key]
        public int EMV_ID { get; set; }
        public string C9F06 { get; set; }
        public string C5F2A_ { get; set; }
        public string C5F36_ { get; set; }
        public string C9F09_ { get; set; }
        public string C9F1A_ { get; set; }
        public string C9F1B_ { get; set; }
        public string C9F33_ { get; set; }
        public string C9F35_ { get; set; }
        public string C9F40_ { get; set; }
        public string C9F66_ { get; set; }
        public string C9F6D_ { get; set; }
        public string DF8117_ { get; set; }
        public string DF8118_ { get; set; }
        public string DF8119_ { get; set; }
        public string DF811A_ { get; set; }
        public string DF811C_ { get; set; }
        public string DF811D_ { get; set; }
        public string DF811F_ { get; set; }
        public string DF8120_ { get; set; }
        public string DF8121_ { get; set; }
        public string DF8122_ { get; set; }
        public string DF8123_ { get; set; }
        public string DF8124_ { get; set; }
        public string DF8125_ { get; set; }
        public string DF8126_ { get; set; }
        public string DF8127_ { get; set; }
        public string DF812D_ { get; set; }
        public string DF8B01_ { get; set; }
        public string DF8B02_ { get; set; }
        public string DF8B03_ { get; set; }
        public string DF8B04_ { get; set; }
        public string DF8B05_ { get; set; }
        public string DF8B06_ { get; set; }
        public string DF8B07_ { get; set; }
        public string DF8B11_ { get; set; }
        public string DF8B12_ { get; set; }
        public string DF8B13_ { get; set; }
        public string DF8B14_ { get; set; }
        public string DF8B15_ { get; set; }
        public string DF8B16_ { get; set; }
        public string DF8B21_ { get; set; }
        public string DF8B22_ { get; set; }


        //public virtual ICollection<VTERM> VTERM { get; set; }
    }
}
