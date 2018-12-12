using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class CaPublicKeys
    {
        public int CaPublicKeysId { get; set; }
        public string Name { get; set; }
        public string CapkRid { get; set; }
        public string CapkIndex { get; set; }
        public string CapkAlgorithmIndicator { get; set; }
        public string CapkModulus { get; set; }
        public string CapkExponent { get; set; }
        public string CapkChecksum { get; set; }
        public string CapkHashAlgorithmIndicator { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
    }
}
