using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.Permission
{
    public class PermissionSearchModel : BaseModel
    {
        public int OBJECTTYPE_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }
    }
}