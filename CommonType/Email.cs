using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace CommonType
{
    public class Email
    {
        public enum EmailPriority
        {
            Low = 0,
            Normal,
            High,
        }

        public enum DeliveryMethod
        {
            Network = 0,
            SpecifiedPickupDirectory,
            PickupDirectoryFromIis,
        }

        public struct MyEmailAttachment
        {
            public Attachment AttachmentData;
            public ContentDisposition Disposition;
        }

        public static bool ValidateEmailAddressFormat(string emailAddress)
        {
            const string strRegex = @"^([a-zA-Z0-9_-.]+)@(([[0-9]{1,3}" +
                                    @".[0-9]{1,3}.[0-9]{1,3}.)|(([a-zA-Z0-9-]+" +
                                    @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(]?)$";
            Regex re = new Regex(strRegex);
            if (re.IsMatch(emailAddress))
                return true;
            return false;
        }

        public static bool ValidateEmailDomain(string emailAddress)
        {
            bool returnVal;
            string[] host = emailAddress.Split('@');
            string hostName = host[1];
            IPHostEntry ipHost = Dns.GetHostEntry(hostName);
            IPEndPoint endPoint = new IPEndPoint(ipHost.AddressList[0], 25);
            Socket s = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                s.Connect(endPoint);
                s.Disconnect(false);
                returnVal = true;
            }
            catch (Exception)
            {
                returnVal = false;
            }
            finally
            {
                if (s.Connected)
                    s.Disconnect(false);
            }
            return returnVal;
        }
    }
}
