using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Acquirer
    {
        public Acquirer()
        {
            Bin = new HashSet<Bin>();
            TerminalAcquirerMap = new HashSet<TerminalAcquirerMap>();
        }

        public int AcquirerId { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string ShortName { get; set; }
        public string AcquirerCode { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<Bin> Bin { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
    }
}
