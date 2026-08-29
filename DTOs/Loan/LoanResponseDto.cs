namespace LoanForge.DTOs.Loan
{
    public class LoanResponseDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
    }
}
