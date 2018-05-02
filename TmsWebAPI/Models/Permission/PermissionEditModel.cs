using FluentValidation.Attributes;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Verisoft.Applications.BackOffice.Models.PermissionProperty;
using Verisoft.Applications.BackOffice.Validator.Permission;

namespace Verisoft.Applications.BackOffice.Models.Permission
{
    [Validator(typeof(PermissionEditModelValidator))]
    public class PermissionEditModel : BaseModel
    {
        public PermissionEditModel()
        {
            PERMISSION_PROPERTIES = new List<PermissionPropertyEditModel>();
        }

        public int PERMISSION_ID { get; set; }

        public int PERMISSION_TYPE_ID { get; set; }

        public int OBJECTTYPE_ID { get; set; }

        public string OBJECTTYPE_NAME { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Display order")]
        [UIHint("Int32Nullable")]
        public int? DISPLAYORDER { get; set; }

        public IList<PermissionPropertyEditModel> PERMISSION_PROPERTIES { get; set; }
    }
}