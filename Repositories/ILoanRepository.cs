using LoanForge.Models;

namespace LoanForge.Repositories
{
    public interface ILoanRepository
    {
        List<LoanModel> GetLoans();
        LoanModel? GetLoan(int id);
        void AddLoan(LoanModel loan);
        void SaveChanges();
        void DeleteLoan(LoanModel loan);
    }
}
