using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.Admin;

namespace Verisoft.Applications.BackOffice.Models.Admin
{
    [Validator(typeof(LoginModelValidator))]
    public class LoginModel
    {
        [DisplayName("Username")]
        public string USERNAME { get; set; }

        [DataType(DataType.Password)]
        [DisplayName("Password")]
        public string PASSWORD { get; set; }
    }
}