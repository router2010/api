namespace TmsWebAPI.Infrastructure
{
    public class SmtpSettings
    {
        public string SmtpAddress { get; set; }
        public int Port { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public bool SSLUsage { get; set; }
        public int SenderId { get; set; }
    }
}