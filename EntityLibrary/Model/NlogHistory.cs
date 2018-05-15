using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class NlogHistory
    {
        [Key]
        public int NlogHistoryId { get; set; }

        [Required]
        [StringLength(500)]
        public string CallSite { get; set; }

        [Required]
        [StringLength(24)]
        public string Date { get; set; }

        [Required]
        public string Exception { get; set; }

        [StringLength(5)]
        public string Level { get; set; }

        [StringLength(100)]
        public string Logger { get; set; }
        public string MachineName { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }

        [StringLength(500)]
        public string Thread { get; set; }

        [StringLength(500)]
        public string UserName { get; set; }
    }
}
