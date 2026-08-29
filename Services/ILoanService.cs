using LoanForge.DTOs.Loan;
using LoanForge.Models;

namespace LoanForge.Services
{
    public interface ILoanService
    {
        List<LoanResponseDto> GetLoans();
        LoanResponseDto? GetLoan(int id);

        int CreateLoan(LoanCreateRequestDto request);
        LoanUpdateRequestDto? UpdateLoan(int id, LoanUpdateRequestDto loan);
        bool DeleteLoan(int Id);
    }
}
