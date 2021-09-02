using System;

namespace TmsWebAPI.Models.Authenticate
{
    public class TokenModel
    {
        public string TokenType { get; set; }
        public string AccessToken { get; set; }
        //public string RefreshToken { get; set; }
        public DateTime Expires { get; set; }

        public long ExpiresIn { get; set; }
    }
    

}