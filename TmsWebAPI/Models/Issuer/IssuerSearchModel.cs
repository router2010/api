using Verisoft.Applications.BackOffice.Models;

namespace TmsWebAPI.Models.Issuer
{
    public class IssuerSearchModel: BaseModel
    {
        public string NAME { get; set; }

        public string DISPLAY_NAME { get; set; }

        public string SHORT_NAME { get; set; }

        public string ISSUER_CODE { get; set; }
    }
}