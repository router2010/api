using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public class RESPONSE_CODES
    {
        [Key]
        public int RESPONSE_CODE_ID { get; set; }
        public string RESPONSE_CODE { get; set; }
        public string INTERNAL_RESPONSE_CODE { get; set; }
        public string INTERNAL_ERROR_MESSAGE { get; set; }
    }
}
