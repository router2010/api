using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CommonTypes.PushService
{
    public interface IPushService
    {
        void Send(string message);
        void Send(string title, string message);
        void Send(string title, string message, string url);
        void Send(string title, string message, string url, string urlTitle);
        void ClientOnUploadValuesCompleted(object sender, UploadValuesCompletedEventArgs uploadValuesCompletedEventArgs);
    }
}
