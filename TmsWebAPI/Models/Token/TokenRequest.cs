using System.ComponentModel.DataAnnotations;

namespace TmsWebAPI.Models.Token
{
    public class TokenRequest
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
