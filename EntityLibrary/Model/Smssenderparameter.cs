using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Smssenderparameter
    {
        public int SmssenderparameterId { get; set; }
        public int SmssenderId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }

        public virtual Smssender Smssender { get; set; }
    }
}
