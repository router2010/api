using Verisoft.EntityLibrary.Model;

namespace Verisoft.Modules.Services.Terminal.Model
{
    public class TerminalMerchantModel
    {
        public Verisoft.EntityLibrary.Model.Terminal Terminal { get; set; }

        public Contactinfo TerminalContactInfo { get; set; }

        public Verisoft.EntityLibrary.Model.Merchant Merchant { get; set; }

        public Contactinfo MerchantContactInfo { get; set; }
    }
}