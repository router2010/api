using FluentValidation.Attributes;
using System.ComponentModel;
using Verisoft.Applications.BackOffice.Validator.ContactInfo;

namespace Verisoft.Applications.BackOffice.Models.ContactInfo
{
    [Validator(typeof(ContactInfoEditModelValidator))]
    public class ContactInfoEditModel
    { 
        public int CONTACTINFO_ID { get; set; }

        public int CONTACTINFOTYPE_ID { get; set; }

        public int OBJECTTYPE_ID { get; set; }

        public int OBJECT_ID { get; set; }

        [DisplayName("Country")]
        public string COUNTRY { get; set; }

        [DisplayName("City")]
        public string CITY { get; set; }

        [DisplayName("Town")]
        public string STATE { get; set; }

        [DisplayName("Street Address")]
        public string ADDRESS { get; set; }

        [DisplayName("ADDRESS2")]
        public string ADDRESS2 { get; set; }

        [DisplayName("Post Code")]
        public string POSTCODE { get; set; }

        [DisplayName("Phone")]
        public string PHONE { get; set; }

        [DisplayName("Mobile")]
        public string MOBILE { get; set; }

        [DisplayName("Fax")]
        public string FAX { get; set; }

        [DisplayName("Email")]
        public string EMAIL { get; set; }

        [DisplayName("Web")]
        public string WEB { get; set; }

        [DisplayName("Tax Info")]
        public string TAXOFFICE { get; set; }

        [DisplayName("Tax Number")]
        public string TAXNUMBER { get; set; }

        [DisplayName("Suffix")]
        public string SUFFIX { get; set; }

        [DisplayName("Contact")]
        public string FIRSTNAME { get; set; }

        [DisplayName("Last Name")]
        public string LASTNAME { get; set; }

        [DisplayName("Alternate Email")]
        public string ALTERNATEEMAIL { get; set; }

        [DisplayName("Alternate Phone")]
        public string ALTERNATEPHONE { get; set; }
    }
}