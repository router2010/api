using FluentValidation.Attributes;
using System.ComponentModel;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Validator.Issuer;

namespace TmsWebAPI.Models.Issuer
{
    [Validator(typeof(IssuerEditModelValidator))]

    public class IssuerEditModel : BaseModel
    {
        public int ISSUER_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Display Name")]
        public string DISPLAY_NAME { get; set; }

        [DisplayName("Short Name")]
        public string SHORT_NAME { get; set; }

        [DisplayName("Code")]
        public string ISSUER_CODE { get; set; }
    }

}
