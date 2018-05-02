using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.EmvProfile
{
    public class EmvProfileSearchModel : BaseModel
    {
        [DisplayName("Name")]
        public string NAME { get; set; }
    }
}