namespace TmsWebAPI.Infrastructure
{
    public class BearerTokenInfo
    {
        public string TokenType { get; set; }
        public string SecurityKey { get; set; }
        public string Issuer { get; set; }

        public string Audience { get; set; }

        public int Expiry { get; set; }
    }
}