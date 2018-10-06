using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.PermissionProperty;

namespace Verisoft.Applications.BackOffice.Models.PermissionProperty
{
    [Validator(typeof(PermissionPropertyEditModelValidator))]
    public class PermissionPropertyEditModel : BaseModel
    {
        public int PERMISSION_PROPERTY_ID { get; set; }

        public int PERMISSION_ID { get; set; }

        public string NAME { get; set; }

        public string VALUE { get; set; }
    }
}