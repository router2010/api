using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.Admin;

namespace Verisoft.Applications.BackOffice.Models.Admin
{
    [Validator(typeof(LoginModelValidator))]
    public class LoginModel
    {
        public string USERNAME { get; set; }

        public string PASSWORD { get; set; }
    }
}