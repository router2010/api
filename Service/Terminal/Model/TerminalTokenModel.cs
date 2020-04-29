using Verisoft.EntityLibrary.Model;

namespace Verisoft.Modules.Services.Terminal.Model
{
    public class TerminalTokenModel
    {
        public string DeviceSerialNo { get; set; }
        public int TerminalDeviceId { get; set; }
        //public string RefreshToken { get; set; }
        public string TerminalCode { get; set; }
    }
}