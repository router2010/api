using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verisoft.EntityLibrary;

namespace EntityLibrary
{
    public partial class CONSTANT
    {
        public CONSTANT()
        {
            this.ACQUIRER = new HashSet<ACQUIRER>();
            this.BIN = new HashSet<BIN>();
            this.BIN1 = new HashSet<BIN>();
            this.BIN2 = new HashSet<BIN>();
            this.BIN3 = new HashSet<BIN>();
            this.BIN4 = new HashSet<BIN>();
            this.CA_PUBLIC_KEYS = new HashSet<CA_PUBLIC_KEYS>();
            this.COMMISSION = new HashSet<COMMISSION>();
            this.COMMISSION1 = new HashSet<COMMISSION>();
            this.COMMUNICATION = new HashSet<COMMUNICATION>();
            this.VTERM_ACQ_BANK = new HashSet<VTERM_ACQ_BANK>();
            this.CONSTANT1 = new HashSet<CONSTANT>();
            this.CONTACTINFO = new HashSet<CONTACTINFO>();
            this.CONTACTINFO1 = new HashSet<CONTACTINFO>();
            this.CURRENCY = new HashSet<CURRENCY>();
            this.EMV_PROFILE = new HashSet<EMV_PROFILE>();
            this.ISSUER = new HashSet<ISSUER>();
            this.MERCHANT_CATEGORY_CODE = new HashSet<MERCHANT_CATEGORY_CODE>();
            this.MERCHANT_CATEGORY_GROUP = new HashSet<MERCHANT_CATEGORY_GROUP>();
            this.MERCHANT = new HashSet<MERCHANT>();
            this.MERCHANT1 = new HashSet<MERCHANT>();
            this.PERMISSION_DATA = new HashSet<PERMISSION_DATA>();
            this.PERMISSION = new HashSet<PERMISSION>();
            this.PERMISSION1 = new HashSet<PERMISSION>();
            this.PERMISSION2 = new HashSet<PERMISSION>();
            this.PERMISSION_PROPERTY = new HashSet<PERMISSION_PROPERTY>();
            this.RESPONSE_DATA = new HashSet<RESPONSE_DATA>();
            this.TERMINAL_ACQUIRER_MAP = new HashSet<TERMINAL_ACQUIRER_MAP>();
            this.TERMINAL_ACQUIRER_MAP1 = new HashSet<TERMINAL_ACQUIRER_MAP>();
            this.TERMINAL = new HashSet<TERMINAL>();
            this.TERMINAL1 = new HashSet<TERMINAL>();
            this.TERMINAL2 = new HashSet<TERMINAL>();
            this.USER2 = new HashSet<USER>();
            this.USER3 = new HashSet<USER>();
        }
        [Key]
        public int CONSTANT_ID { get; set; }
        public string CONSTANT_NAME { get; set; }
        public string CONSTANT_VALUE { get; set; }
        public string CONSTANT_DISPLAY { get; set; }
        public short? DISPLAYORDER { get; set; }
        public string PAGE_TITLE { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }

        public virtual ICollection<ACQUIRER> ACQUIRER { get; set; }
        public virtual ICollection<BIN> BIN { get; set; }
        public virtual ICollection<BIN> BIN1 { get; set; }
        public virtual ICollection<BIN> BIN2 { get; set; }
        public virtual ICollection<BIN> BIN3 { get; set; }
        public virtual ICollection<BIN> BIN4 { get; set; }
        public virtual ICollection<CA_PUBLIC_KEYS> CA_PUBLIC_KEYS { get; set; }
        public virtual ICollection<COMMISSION> COMMISSION { get; set; }
        public virtual ICollection<COMMISSION> COMMISSION1 { get; set; }
        public virtual ICollection<COMMUNICATION> COMMUNICATION { get; set; }
        public virtual ICollection<VTERM_ACQ_BANK> VTERM_ACQ_BANK { get; set; }
        public virtual ICollection<CONSTANT> CONSTANT1 { get; set; }
        public virtual CONSTANT CONSTANT2 { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
        public virtual ICollection<CONTACTINFO> CONTACTINFO { get; set; }
        public virtual ICollection<CONTACTINFO> CONTACTINFO1 { get; set; }
        public virtual ICollection<CURRENCY> CURRENCY { get; set; }
        public virtual ICollection<EMV_PROFILE> EMV_PROFILE { get; set; }
        public virtual ICollection<ISSUER> ISSUER { get; set; }
        public virtual ICollection<MERCHANT_CATEGORY_CODE> MERCHANT_CATEGORY_CODE { get; set; }
        public virtual ICollection<MERCHANT_CATEGORY_GROUP> MERCHANT_CATEGORY_GROUP { get; set; }
        public virtual ICollection<MERCHANT> MERCHANT { get; set; }
        public virtual ICollection<MERCHANT> MERCHANT1 { get; set; }
        public virtual ICollection<PERMISSION_DATA> PERMISSION_DATA { get; set; }
        public virtual ICollection<PERMISSION> PERMISSION { get; set; }
        public virtual ICollection<PERMISSION> PERMISSION1 { get; set; }
        public virtual ICollection<PERMISSION> PERMISSION2 { get; set; }
        public virtual ICollection<PERMISSION_PROPERTY> PERMISSION_PROPERTY { get; set; }
        public virtual ICollection<RESPONSE_DATA> RESPONSE_DATA { get; set; }
        public virtual ICollection<TERMINAL_ACQUIRER_MAP> TERMINAL_ACQUIRER_MAP { get; set; }
        public virtual ICollection<TERMINAL_ACQUIRER_MAP> TERMINAL_ACQUIRER_MAP1 { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL1 { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL2 { get; set; }
        public virtual ICollection<USER> USER2 { get; set; }
        public virtual ICollection<USER> USER3 { get; set; }
    }
}
