using System.ComponentModel.DataAnnotations;

namespace employee.api.DTO
{
    public class VerifySalesRecordRequest
    {
        [Required]
        public bool Approved { get; set; }

        public string? Remarks { get; set; }
    }
}
