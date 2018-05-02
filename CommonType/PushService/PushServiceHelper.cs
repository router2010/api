using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonTypes.PushService
{
    public class PushServiceHelper
    {
        private static IPushService _pushMessage;
        public static IPushService Get()
        {
            _pushMessage = new Pushover();
            return _pushMessage;
        }
    }
}
