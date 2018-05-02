using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Verisoft.Applications.BackOffice.Validator.Acquirer;
using FluentValidation.Attributes;


namespace Verisoft.Applications.BackOffice.Models.Acquirer
{
    [Validator(typeof(AcquirerEditModelValidator))]
    public class AcquirerEditModel : BaseModel
    {
        public int ACQUIRER_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Display Name")]
        public string DISPLAY_NAME { get; set; }

        [DisplayName("Short Name")]
        public string SHORT_NAME { get; set; }

        [DisplayName("Code")]
        public string ACQUIRER_CODE { get; set; }
    }
}