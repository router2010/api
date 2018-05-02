using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Verisoft.EntityLibrary;

namespace EntityLibrary
{
    public partial class USER
    {
        public USER()
        {
            this.ACQUIRER = new HashSet<ACQUIRER>();
            this.ACQUIRER1 = new HashSet<ACQUIRER>();
            this.BIN = new HashSet<BIN>();
            this.BIN1 = new HashSet<BIN>();
            this.CA_PUBLIC_KEYS = new HashSet<CA_PUBLIC_KEYS>();
            this.CA_PUBLIC_KEYS1 = new HashSet<CA_PUBLIC_KEYS>();
            this.COMMISSION = new HashSet<COMMISSION>();
            this.COMMISSION1 = new HashSet<COMMISSION>();
            this.COMMUNICATION = new HashSet<COMMUNICATION>();
            this.COMMUNICATION1 = new HashSet<COMMUNICATION>();
            this.CONSTANT = new HashSet<CONSTANT>();
            this.CONSTANT1 = new HashSet<CONSTANT>();
            this.CONTACTINFO = new HashSet<CONTACTINFO>();
            this.CONTACTINFO1 = new HashSet<CONTACTINFO>();
            this.CURRENCY = new HashSet<CURRENCY>();
            this.CURRENCY1 = new HashSet<CURRENCY>();
            this.EMV_PROFILE = new HashSet<EMV_PROFILE>();
            this.EMV_PROFILE1 = new HashSet<EMV_PROFILE>();
            this.ISSUER = new HashSet<ISSUER>();
            this.ISSUER1 = new HashSet<ISSUER>();
            this.MERCHANT = new HashSet<MERCHANT>();
            this.MERCHANT1 = new HashSet<MERCHANT>();
            this.PERMISSION = new HashSet<PERMISSION>();
            this.PERMISSION1 = new HashSet<PERMISSION>();
            this.PERMISSION_DATA = new HashSet<PERMISSION_DATA>();
            this.PERMISSION_PROPERTY = new HashSet<PERMISSION_PROPERTY>();
            this.PERMISSION_PROPERTY1 = new HashSet<PERMISSION_PROPERTY>();
            this.TERMINAL = new HashSet<TERMINAL>();
            this.TERMINAL1 = new HashSet<TERMINAL>();
            this.TERMINAL_ACQUIRER_MAP = new HashSet<TERMINAL_ACQUIRER_MAP>();
            this.TERMINAL_ACQUIRER_MAP1 = new HashSet<TERMINAL_ACQUIRER_MAP>();
            this.AUDIT_LOG = new HashSet<AUDIT_LOG>();
            this.RESPONSE_DATA = new HashSet<RESPONSE_DATA>();
            this.RESPONSE_DATA1 = new HashSet<RESPONSE_DATA>();
        }

        [Key]

        public int USER_ID { get; set; }

        public int USERTYPE_ID { get; set; }
        public string NAME { get; set; }
        public string SURNAME { get; set; }
        public string SUFFIX { get; set; }
        public string USERNAME { get; set; }
        public string PASSWORD { get; set; }
        public string EMAIL { get; set; }
        public DateTime? CHANGEPASSWORDDATE { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }

        public virtual ICollection<ACQUIRER> ACQUIRER { get; set; }
        public virtual ICollection<ACQUIRER> ACQUIRER1 { get; set; }
        public virtual ICollection<BIN> BIN { get; set; }
        public virtual ICollection<BIN> BIN1 { get; set; }
        public virtual ICollection<CA_PUBLIC_KEYS> CA_PUBLIC_KEYS { get; set; }
        public virtual ICollection<CA_PUBLIC_KEYS> CA_PUBLIC_KEYS1 { get; set; }
        public virtual ICollection<COMMISSION> COMMISSION { get; set; }
        public virtual ICollection<COMMISSION> COMMISSION1 { get; set; }
        public virtual ICollection<COMMUNICATION> COMMUNICATION { get; set; }
        public virtual ICollection<COMMUNICATION> COMMUNICATION1 { get; set; }
        public virtual ICollection<CONSTANT> CONSTANT { get; set; }
        public virtual ICollection<CONSTANT> CONSTANT1 { get; set; }
        public virtual CONSTANT CONSTANT2 { get; set; }
        public virtual CONSTANT CONSTANT3 { get; set; }
        public virtual ICollection<CONTACTINFO> CONTACTINFO { get; set; }
        public virtual ICollection<CONTACTINFO> CONTACTINFO1 { get; set; }
        public virtual ICollection<CURRENCY> CURRENCY { get; set; }
        public virtual ICollection<CURRENCY> CURRENCY1 { get; set; }
        public virtual ICollection<EMV_PROFILE> EMV_PROFILE { get; set; }
        public virtual ICollection<EMV_PROFILE> EMV_PROFILE1 { get; set; }
        public virtual ICollection<ISSUER> ISSUER { get; set; }
        public virtual ICollection<ISSUER> ISSUER1 { get; set; }
        public virtual ICollection<MERCHANT> MERCHANT { get; set; }
        public virtual ICollection<MERCHANT> MERCHANT1 { get; set; }
        public virtual ICollection<PERMISSION> PERMISSION { get; set; }
        public virtual ICollection<PERMISSION> PERMISSION1 { get; set; }
        public virtual ICollection<PERMISSION_DATA> PERMISSION_DATA { get; set; }
        public virtual ICollection<PERMISSION_PROPERTY> PERMISSION_PROPERTY { get; set; }
        public virtual ICollection<PERMISSION_PROPERTY> PERMISSION_PROPERTY1 { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL1 { get; set; }
        public virtual ICollection<TERMINAL_ACQUIRER_MAP> TERMINAL_ACQUIRER_MAP { get; set; }
        public virtual ICollection<TERMINAL_ACQUIRER_MAP> TERMINAL_ACQUIRER_MAP1 { get; set; }
        public virtual ICollection<AUDIT_LOG> AUDIT_LOG { get; set; }
        public virtual ICollection<RESPONSE_DATA> RESPONSE_DATA { get; set; }
        public virtual ICollection<RESPONSE_DATA> RESPONSE_DATA1 { get; set; }
    }
}
