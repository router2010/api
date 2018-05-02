using System.Collections.Generic;

namespace Verisoft.Applications.BackOffice.Models.Permission
{
    public class PermissionModel
    {
        public PermissionModel()
        {
            PERMISSION_PROPERTIES = new List<PermissionPropertyModel>();
        }

        public int PERMISSION_ID { get; set; }

        public string NAME { get; set; }

        public int DISPLAYORDER { get; set; }

        public IList<PermissionPropertyModel> PERMISSION_PROPERTIES { get; set; }
    }

    public class PermissionPropertyModel
    {
        public int PERMISSION_PROPERTY_ID { get; set; }

        public int OBJECTTYPE_ID { get; set; }

        public int PERMISSION_ID { get; set; }

        public string NAME { get; set; }

        public string VALUE { get; set; }

        public bool CHECKED { get; set; }

        public bool DISABLED { get; set; }
    }
}