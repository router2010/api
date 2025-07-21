using Microsoft.AspNetCore.Mvc;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionHostController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public TransactionHostController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public IActionResult GetTransactionHosts()
        {
            var transactionHosts = _unitOfWork.TransactionHostRepository.GetTransactionHosts();
            if (transactionHosts == null)
            {
                return NotFound("No Transaction Hosts found.");
            }

            return Ok(transactionHosts);

        }
    }
}
