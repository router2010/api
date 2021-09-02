using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Validator.Issuer;

namespace TmsWebAPI.Models.Issuer
{
    [Validator(typeof(IssuerEditModelValidator))]

    public class IssuerEditModel : BaseModel
    {
        public int ISSUER_ID { get; set; }

        public string NAME { get; set; }

        public string DISPLAY_NAME { get; set; }

        public string SHORT_NAME { get; set; }

        public string ISSUER_CODE { get; set; }
    }

}