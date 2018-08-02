using CommonModules.CommonType;
//using Log;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Security.Bearer.Helpers;
using TmsWebAPI.Models.Token;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [AllowAnonymous()]
    public class TokenController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly ILogger _logger;

        public TokenController(IUnitOfWork unitOfWork/*, ILogger logger*/)
        {
            _unitOfWork = unitOfWork;
            //_logger = logger;
        }

        [HttpPost]
        public IActionResult CreateToken([FromBody]TokenRequest model)
        {
            var user = _unitOfWork.Repository<User>().FindFirstBy(r => r.Username == model.Username); 

            if (user != null && PasswordHash.ValidatePassword(model.Password, user.Password))
            {
                var token = new JwtTokenBuilder()
                                .AddSecurityKey(JwtSecurityKey.Create("wdcpr5Ff5YahZdc4gfubb7pDasU9yb78"))
                                .AddSubject(user.Username)
                                .AddIssuer("TmsWebAPI")
                                .AddAudience("TmsWebAPI")
                                .AddClaim("MembershipId", user.UserId.ToString())
                                .AddExpiry(1)
                                .Build();

                return Ok(token.Value);
            }
            return Unauthorized();
        }
    }
}
