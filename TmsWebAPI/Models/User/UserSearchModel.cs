using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace Verisoft.Applications.BackOffice.Models.User
{
    public class UserSearchModel : BaseModel
    {
        public string NAME { get; set; }

        public string SURNAME { get; set; }

        public string USERNAME { get; set; }

        public string EMAIL { get; set; }

        public int? USERTYPE_ID { get; set; }
    }
}