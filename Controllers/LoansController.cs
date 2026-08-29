
using LoanForge.DTOs.Loan;
using LoanForge.Models;
using LoanForge.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoanForge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        // Learning Git feature branch workflow
        private readonly ILoanService _loanService;
        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }
        [HttpGet("{id}")]
        public IActionResult GetLoanbyId(int id)
        {
            var loan = _loanService.GetLoan(id);
            if (loan == null)
            {
                return NotFound();
            }
            return Ok(loan);
        }

        [HttpGet]
        public IActionResult GetLoans()
        {
            var loans = _loanService.GetLoans();
            return Ok(loans);
        }
        [HttpPost]
        public IActionResult CreateLoan(LoanCreateRequestDto loan)
        {
            int newId = _loanService.CreateLoan(loan);
            return CreatedAtAction(nameof(GetLoanbyId), new { id = newId }, loan);    
        }
        [HttpPut("{id}")]
        public IActionResult UpdateLoan(int id, LoanUpdateRequestDto loan)
        {
            var updatedLoan = _loanService.UpdateLoan(id,loan);
            if (updatedLoan == null)
            {
                return NotFound();
            }
            return Ok(updatedLoan);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteLoan(int id)
        {
            var isDeleted = _loanService.DeleteLoan(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
