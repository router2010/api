using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Chain
    {
        public Chain()
        {
            Merchant = new HashSet<Merchant>();
        }

        public int ChainId { get; set; }
        public string Name { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<Merchant> Merchant { get; set; }
    }
}
