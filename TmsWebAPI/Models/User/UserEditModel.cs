using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.User;

namespace Verisoft.Applications.BackOffice.Models.User
{
    [Validator(typeof(UserEditModelValidator))]
    public class UserEditModel : BaseModel
    {
        public int USER_ID { get; set; }

        public string NAME { get; set; }

        public string SURNAME { get; set; }

        public string USERNAME { get; set; }

        public string PASSWORD { get; set; }

        public string REPASSWORD { get; set; }

        public string EMAIL { get; set; }

        public int? USERTYPE_ID { get; set; }
    }
}