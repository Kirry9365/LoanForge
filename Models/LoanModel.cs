using System.ComponentModel.DataAnnotations;

namespace LoanForge.Models
{
    public class LoanModel
    {
        [Key]
        public int LoanId { get; set; }
        
        public string CustomerName { get; set; } = string.Empty;
        
        public decimal LoanAmount { get; set; }
    }
}
