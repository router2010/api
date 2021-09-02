using System.Net;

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
