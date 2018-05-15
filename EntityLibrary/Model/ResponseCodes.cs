using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class ResponseCodes
    {
        [Key]
        public int ResponseCodeId { get; set; }

        [Required]
        [StringLength(2)]
        public string ResponseCode { get; set; }

        [Required]
        [StringLength(4)]
        public string InternalResponseCode { get; set; }

        [Required]
        [StringLength(255)]
        public string InternalErrorMessage { get; set; }
    }
}
