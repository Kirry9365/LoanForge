using LoanForge.DTOs.Loan;
using LoanForge.Models;
using LoanForge.Repositories;

namespace LoanForge.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }
        public List<LoanResponseDto> GetLoans()
        {
            List<LoanResponseDto> loanResponseDtos = new List<LoanResponseDto>();
            var listLoans = _loanRepository.GetLoans();
            foreach (var item in listLoans)
            {
                LoanResponseDto dto = new LoanResponseDto();
                dto.Id = item.LoanId;
                dto.CustomerName = item.CustomerName;
                dto.LoanAmount = item.LoanAmount;
                loanResponseDtos.Add(dto);
            }
            return loanResponseDtos;
        }

        public LoanResponseDto? GetLoan(int id)
        {
            var loan = _loanRepository.GetLoan(id);
            if (loan == null)
            {
                return null;
            }
            LoanResponseDto dto = new LoanResponseDto();
            dto.Id = loan.LoanId;
            dto.CustomerName = loan.CustomerName;
            dto.LoanAmount = loan.LoanAmount;
            return dto;
        }

        public int CreateLoan(LoanCreateRequestDto loan)
        {
            LoanModel loanModel = new LoanModel
            {
                CustomerName = loan.CustomerName,
                LoanAmount = loan.LoanAmount,
            };
            _loanRepository.AddLoan(loanModel);
            _loanRepository.SaveChanges();
            return loanModel.LoanId;
        }

        public LoanUpdateRequestDto? UpdateLoan(int id, LoanUpdateRequestDto loan)
        { 
            var respLoan = _loanRepository.GetLoan(id);
            if (respLoan == null)
                return null;
            respLoan.CustomerName = loan.CustomerName;
            respLoan.LoanAmount = loan.LoanAmount;
            _loanRepository.SaveChanges();
            LoanUpdateRequestDto resObj = new LoanUpdateRequestDto
            {
                CustomerName = respLoan.CustomerName,
                LoanAmount = respLoan.LoanAmount
            };
            return resObj;
        }

        public bool DeleteLoan(int Id)
        { 
            var loan = _loanRepository.GetLoan(Id);
            if(loan == null)
                return false;
            _loanRepository.DeleteLoan(loan);
            _loanRepository.SaveChanges();
            return true;
        }
    }
}
