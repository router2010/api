using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class EMV_PROFILE
    {
        [Key]
        public int EMV_PROFILE_ID { get; set; }
        public string NAME { get; set; }
        public string AID_TERMINAL { get; set; }
        public string TERMINAL_TYPE { get; set; }
        public string TERMINAL_CAPABILITIES { get; set; }
        public string ADDITIONAL_TERMINAL_CAPABILITIES { get; set; }
        public string TERMINAL_COUNTRY_CODE { get; set; }
        public string TRANSACTION_CURRENCY_CODE { get; set; }
        public string TRANSACTION_CURRENCY_EXPONENT { get; set; }
        public string THRESHOLD_VALUE_FOR_BIASED_RANDOM_SELECTION { get; set; }
        public string DDOL { get; set; }
        public string TDOL { get; set; }
        public string MAX_TARGET_PERC_USED_FOR_BIASED_RANDOM_SEL { get; set; }
        public string TARGET_PERC_USED_FOR_RANDOM_SELECTION { get; set; }
        public string TAC_DEFAULT { get; set; }
        public string TAC_DENIAL { get; set; }
        public string TAC_ONLINE { get; set; }
        public string TERMINAL_APPLICATION_VERSION_NUMBER { get; set; }
        public decimal? EMV_TERMINAL_FLOOR_LIMIT { get; set; }
        public string APPLICATION_SELECTION_INDICATOR { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
    }
}
