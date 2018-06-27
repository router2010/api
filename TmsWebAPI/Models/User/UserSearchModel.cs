using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.User
{
    public class UserSearchModel : BaseModel
    {
        //public UserSearchModel()
        //{
        //    USERTYPE_LIST = new List<SelectListItem>();
        //}

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Surname")]
        public string SURNAME { get; set; }

        [DisplayName("Username")]
        public string USERNAME { get; set; }

        [DisplayName("Email")]
        public string EMAIL { get; set; }

        [DisplayName("User Type")]
        public int? USERTYPE_ID { get; set; }

        //public IList<SelectListItem> USERTYPE_LIST { get; set; }
    }
}