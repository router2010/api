using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model

{
    public partial class TerminalDevice
    {
        public int TerminalDeviceId { get; set; }
        public int TerminalId { get; set; }
        public int DeviceType { get; set; }
        public string DeviceSerialNo { get; set; }
        public DateTime Insertdate { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int Status { get; set; }

        public Constant DeviceTypeNavigation { get; set; }
        public Constant StatusNavigation { get; set; }
        public Terminal Terminal { get; set; }
    }
}
