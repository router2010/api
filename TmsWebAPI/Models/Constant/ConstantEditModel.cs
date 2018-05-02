using FluentValidation.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Verisoft.Applications.BackOffice.Validator.Constant;

namespace Verisoft.Applications.BackOffice.Models.Constant
{
    [Validator(typeof(ConstantEditModelValidator))]
    public class ConstantEditModel : BaseModel
    {
        public int CONSTANT_ID { get; set; }

        [DisplayName("Parametre")]
        public string CONSTANT_NAME { get; set; }

        [DisplayName("Parametre Name")]
        public string CONSTANT_DISPLAY { get; set; }

        [DisplayName("Display order")]
        [UIHint("Int32Nullable")]
        public int? DISPLAYORDER { get; set; }

        public string PAGE_TITLE { get; set; }
    }
}