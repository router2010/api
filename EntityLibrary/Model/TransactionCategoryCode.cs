using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class TransactionCategoryCode
    {
        public TransactionCategoryCode()
        {
            TerminalAcquirerMap = new HashSet<TerminalAcquirerMap>();
        }

        public int TransactionCategoryCodeId { get; set; }
        public string Categorycode { get; set; }
        public string Name { get; set; }
        public int Status { get; set; }

        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
    }
}
