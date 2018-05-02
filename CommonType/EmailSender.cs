using CommonType;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace Verisoft.CommonModules.CommonTypes
{
    public class EmailSender : Email, IDisposable
    {
        public EmailSender()
        {
            To = new List<MailAddress>();
            Cc = new List<MailAddress>();
            Bcc = new List<MailAddress>();
            _attachments = new List<MyEmailAttachment>();
            //Smtpserver = ConfigManager.GetConfigValue<string>("SmtpAddress");
            //Smtpport = ConfigManager.GetConfigValue<int>("SmtpPort");
            //SetSmtpCredentials(ConfigManager.GetConfigValue<string>("SMTPCredentialsUserName"), ConfigManager.GetConfigValue<string>("SMTPCredentialsPassword"));
        }

        private string _smtpuser;
        private string _smtppassword;
        private string _smtpdomain;
        private bool _usingsmtpauth;
        private readonly List<MyEmailAttachment> _attachments;
        private MailPriority _priority;

        private SmtpDeliveryMethod _deliveryMethod;

        public List<MailAddress> To { get; set; }

        public List<MailAddress> Cc { get; set; }

        public List<MailAddress> Bcc { get; set; }

        public MailAddress From { get; set; }

        private string Smtpserver { get; set; }

        private int Smtpport { get; set; }

        public bool Enablessl { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public bool Ishtml { get; set; }

        public EmailPriority Priority
        {
            get
            {
                switch (_priority)
                {
                    case MailPriority.Low:
                        return EmailPriority.Low;
                    case MailPriority.High:
                        return EmailPriority.High;
                    default:
                        return EmailPriority.Normal;
                }
            }
            set
            {
                switch (value)
                {
                    case EmailPriority.Low:
                        _priority = MailPriority.Low;
                        break;
                    case EmailPriority.High:
                        _priority = MailPriority.High;
                        break;
                    default:
                        _priority = MailPriority.Normal;
                        break;
                }
            }
        }

        public DeliveryMethod Deliverymethod
        {
            get
            {
                switch (_deliveryMethod)
                {
                    case SmtpDeliveryMethod.Network:
                        return DeliveryMethod.Network;
                    case SmtpDeliveryMethod.SpecifiedPickupDirectory:
                        return DeliveryMethod.SpecifiedPickupDirectory;
                    case SmtpDeliveryMethod.PickupDirectoryFromIis:
                        return DeliveryMethod.PickupDirectoryFromIis;
                    default:
                        return DeliveryMethod.Network;
                }
            }
            set
            {
                switch (value)
                {
                    case DeliveryMethod.Network:
                        _deliveryMethod = SmtpDeliveryMethod.Network;
                        break;
                    case DeliveryMethod.SpecifiedPickupDirectory:
                        _deliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                        break;
                    case DeliveryMethod.PickupDirectoryFromIis:
                        _deliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
                        break;
                    default:
                        _deliveryMethod = SmtpDeliveryMethod.Network;
                        break;
                }
            }
        }

        private void SetSmtpCredentials(string username, string password, string domain = "")
        {
            if (!string.IsNullOrEmpty(username))
            {
                _smtpuser = username;
                _smtppassword = password;
                if (!string.IsNullOrEmpty(domain))
                    _smtpdomain = domain;
                else
                    _smtpdomain = "";
                _usingsmtpauth = true;
            }
            else
                _usingsmtpauth = false;
        }

        public bool AddAttachment(string fileName, string filePath)
        {
            if (!File.Exists(filePath))
                throw new ArgumentNullException("Attachment file does not exist");
            try
            {
                Attachment data = new Attachment(filePath, MediaTypeNames.Application.Octet);
                ContentDisposition disposition = data.ContentDisposition;
                disposition.FileName = fileName;
                disposition.CreationDate = File.GetCreationTime(filePath);
                disposition.ModificationDate = File.GetLastWriteTime(filePath);
                disposition.ReadDate = File.GetLastAccessTime(filePath);
                MyEmailAttachment attachment = new MyEmailAttachment
                {
                    AttachmentData = data,
                    Disposition = disposition
                };
                _attachments.Add(attachment);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Send()
        {
            if (To.Count <= 0)
            {
                throw new ArgumentException("TO Email address is not set");
            }
            if (string.IsNullOrEmpty(From.Address))
            {
                throw new ArgumentException("FROM Email address is not set");
            }
            if (string.IsNullOrEmpty(Subject))
            {
                throw new ArgumentException("Subject is not set");
            }
            if (string.IsNullOrEmpty(Smtpserver))
            {
                throw new ArgumentException("SMTP server is not set");
            }
            if (Smtpport <= 0)
            {
                throw new ArgumentException("SMTP server port is not set");
            }

            MailMessage mail = new MailMessage
            {
                Subject = Subject,
                Body = Body,
                IsBodyHtml = Ishtml,
                From = From,
                Priority = _priority
            };
            foreach (MailAddress address in To)
            {
                mail.To.Add(address);
            }
            if (Cc.Count > 0)
            {
                foreach (MailAddress address in Cc)
                {
                    mail.CC.Add(address);
                }
            }
            if (Bcc.Count > 0)
            {
                foreach (MailAddress address in Bcc)
                {
                    mail.Bcc.Add(address);
                }
            }
            SmtpClient client = new SmtpClient(Smtpserver, Smtpport)
            {
                EnableSsl = Enablessl,
                DeliveryMethod = _deliveryMethod
            };
            if (_usingsmtpauth)
            {
                if (!string.IsNullOrEmpty(_smtpdomain))
                {
                    client.Credentials = new NetworkCredential(_smtpuser, _smtppassword, _smtpdomain);
                }
                else
                {
                    client.Credentials = new NetworkCredential(_smtpuser, _smtppassword);
                }
            }
            foreach (MyEmailAttachment attachment in _attachments)
            {
                mail.Attachments.Add(attachment.AttachmentData);
            }
            client.Send(mail);
        }

        public void Dispose()
        {
            _attachments.Clear();
            To.Clear();
            Cc.Clear();
            Bcc.Clear();
        }
    }
}