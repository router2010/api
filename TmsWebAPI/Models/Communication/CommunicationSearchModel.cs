using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Communication
{
    public class CommunicationSearchModel : BaseModel
    {
        [DisplayName("Name")]
        public string NAME { get; set; }
    }
}