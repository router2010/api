using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class TableVersions
    {
        public int VersionId { get; set; }
        public int TableId { get; set; }
        public string TableVersion { get; set; }
    }
}
