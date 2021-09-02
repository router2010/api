
namespace Verisoft.Applications.BackOffice.Models.Terminal
{
    public class TerminalSearchModel : BaseModel
    {
        public string TERMINAL_CODE { get; set; }

        public string SERIAL_NO { get; set; }

        public int? MERCHANT_ID { get; set; }

        public string STORE_NO { get; set; }

        public string ECR_NO { get; set; }
    }
}