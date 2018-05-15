using System;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Contactinfo
    {
        [Key]
        public int ContactinfoId { get; set; }
        public int ContactinfotypeId { get; set; }
        public int ObjecttypeId { get; set; }
        public int ObjectId { get; set; }

        [StringLength(50)]
        public string Country { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(50)]
        public string State { get; set; }

        [StringLength(240)]
        public string Address { get; set; }

        [StringLength(240)]
        public string Address2 { get; set; }

        [StringLength(10)]
        public string Postcode { get; set; }

        [StringLength(10)]
        public string Phone { get; set; }

        [StringLength(10)]
        public string Mobile { get; set; }

        [StringLength(10)]
        public string Fax { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Web { get; set; }

        [StringLength(20)]
        public string Taxoffice { get; set; }

        [StringLength(10)]
        public string Taxnumber { get; set; }

        [StringLength(25)]
        public string Suffix { get; set; }

        [StringLength(50)]
        public string Firstname { get; set; }

        [StringLength(50)]
        public string Lastname { get; set; }

        [StringLength(50)]
        public string Alternateemail { get; set; }

        [StringLength(30)]
        public string Alternatephone { get; set; }
        public DateTime Insertdate { get; set; }
        public int? InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }

        public Constant Contactinfotype { get; set; }
        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant Objecttype { get; set; }
    }
}
