using Verisoft.Applications.BackOffice.Validator.Acquirer;
using FluentValidation.Attributes;


namespace Verisoft.Applications.BackOffice.Models.Acquirer
{
    [Validator(typeof(AcquirerEditModelValidator))]
    public class AcquirerEditModel : BaseModel
    {
        public int ACQUIRER_ID { get; set; }

        public string NAME { get; set; }

        public string DISPLAY_NAME { get; set; }

        public string SHORT_NAME { get; set; }

        public string ACQUIRER_CODE { get; set; }
    }
}