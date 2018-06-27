using FluentValidation.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;
using Verisoft.Applications.BackOffice.Validator.User;

namespace Verisoft.Applications.BackOffice.Models.User
{
    [Validator(typeof(UserEditModelValidator))]
    public class UserEditModel : BaseModel
    {
        //public UserEditModel()
        //{
        //    USERTYPE_LIST = new List<SelectListItem>();
        //}
        public int USER_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Surname")]
        public string SURNAME { get; set; }

        [DisplayName("Username")]
        public string USERNAME { get; set; }

        [DisplayName("Password")]
        public string PASSWORD { get; set; }

        [DisplayName("Re Password")]
        public string REPASSWORD { get; set; }

        [DisplayName("Email")]
        public string EMAIL { get; set; }

        [DisplayName("User Type")]
        public int? USERTYPE_ID { get; set; }

       // public IList<SelectListItem> USERTYPE_LIST { get; set; }
    }
}