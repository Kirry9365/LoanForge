using System.ComponentModel.DataAnnotations;

namespace LoanForge.DTOs.Loan
{
    public class LoanUpdateRequestDto
    {
        [Required(ErrorMessage = "CustomerName is a mandatory field")]
        public string CustomerName { get; set; }
        [Required, Range(1, 1000000, ErrorMessage = "LoanAmount is sould be between ₹1 and ₹1,00,00,000.")]
        public decimal LoanAmount { get; set; }
    }
}
