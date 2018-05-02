using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Constant
{
    public class ConstantSearchModel : BaseModel
    {
        public string CONSTANT_NAME { get; set; }

        [DisplayName("Parameter Name")]
        public string CONSTANT_DISPLAY { get; set; }
    }
}