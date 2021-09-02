using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.Constant;

namespace Verisoft.Applications.BackOffice.Models.Constant
{
    [Validator(typeof(ConstantEditModelValidator))]
    public class ConstantEditModel : BaseModel
    {
        public int CONSTANT_ID { get; set; }

        public string CONSTANT_NAME { get; set; }

        public string CONSTANT_DISPLAY { get; set; }

        public int? DISPLAYORDER { get; set; }

        public string PAGE_TITLE { get; set; }
    }
}