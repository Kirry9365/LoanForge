using LoanForge.Data;
using LoanForge.Models;

namespace LoanForge.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LoanDbContext _context;
        public LoanRepository(LoanDbContext context)
        {
            _context = context;
        }
        //private readonly List<LoanModel> _loans = new()
        //{
        //    new LoanModel {
        //        LoanId = 1,
        //        CustomerName = "Kiran",
        //        LoanAmount = 1000
        //    },
        //    new LoanModel {
        //        LoanId= 2,
        //        CustomerName = "Kiran2",
        //        LoanAmount= 2000
        //    }
        //};

        public List<LoanModel> GetLoans()
        {
            return _context.Loans.ToList();
        }

        public LoanModel? GetLoan(int loanId)
        { 
            return _context.Loans.Where(x=>x.LoanId == loanId).FirstOrDefault();
        }
        public void AddLoan(LoanModel loan)
        { 
            _context.Loans.Add(loan);
        }

        public void SaveChanges()
        { 
            _context.SaveChanges();
        }

        public void DeleteLoan(LoanModel loan)
        {
            _context.Remove(loan);
        }


    }
}
