using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CommonTypes.PushService
{
    public class Pushover : IPushService
    {
        
        public object ConfigManager { get; private set; }

        public void ClientOnUploadValuesCompleted(object sender, UploadValuesCompletedEventArgs uploadValuesCompletedEventArgs)
        {
            //var result = Encoding.ASCII.GetString(uploadValuesCompletedEventArgs.Result);
            //DO NOTHING
        }

        public void Send(string message)
        {
            Send(string.Empty, message, string.Empty, string.Empty);
        }

        public void Send(string title, string message)
        {
            Send(title, message, string.Empty, string.Empty);
        }

        public void Send(string title, string message, string url)
        {
            Send(title, message, url, string.Empty);
        }

        public void Send(string title, string message, string url, string urlTitle)
        {           
            
            //if (!Convert.ToBoolean(ConfigManager.GetConfigValue<bool>("PushMessageActive")))
            //    return;

            //try
            //{
                
            //    var client = new WebClient();
            //    client.Headers.Add("Content-Type", "application/x-www-form-urlencoded");

            //    message += " ||UserName = " + (!string.IsNullOrEmpty(UserProfile.Current.UserName)
            //                   ? UserProfile.Current.UserName
            //                   : "none") + "||";


            //    var apiUrl = new Uri(ConfigManager.GetConfigValue<string>("PushoverUrl"));
            //    var token = ConfigManager.GetConfigValue<string>("PushoverToken");
            //    var userGroup = ConfigManager.GetConfigValue<string>("PushoverUserGroup");

            //    var data = new NameValueCollection
            //    {
            //        {"token", token},
            //        {"user", userGroup},
            //        {"message", message},
            //        {"title", title},
            //        {"url", url},
            //        {"url_title", urlTitle}
            //    };

            //    client.UploadValuesCompleted += ClientOnUploadValuesCompleted;
            //    client.UploadValuesAsync(apiUrl, "POST", data);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }
    }
}
