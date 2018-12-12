using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Contactinfo
    {
        public int ContactinfoId { get; set; }
        public int ContactinfotypeId { get; set; }
        public int ObjecttypeId { get; set; }
        public int ObjectId { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Address { get; set; }
        public string Address2 { get; set; }
        public string Postcode { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Web { get; set; }
        public string Taxoffice { get; set; }
        public string Taxnumber { get; set; }
        public string Suffix { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Alternateemail { get; set; }
        public string Alternatephone { get; set; }
        public DateTime Insertdate { get; set; }
        public int? InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }

        public virtual Constant Contactinfotype { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant Objecttype { get; set; }
    }
}
