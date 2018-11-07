using System;
using System.Linq;
using System.Text;
using CommonModules.CommonType;
using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Security.Bearer.Helpers;
using TmsWebAPI.Infrastructure;
using TmsWebAPI.Models.Authenticate;
using TmsWebAPI.Models.Token;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class AuthenticateController : Controller
    {
        private readonly BearerTokenInfo _bearerTokenInfo;
        private readonly IUnitOfWork _unitOfWork;

        public AuthenticateController(IOptions<BearerTokenInfo> bearerTokenInfo, IUnitOfWork unitOfWork)
        {
            _bearerTokenInfo = bearerTokenInfo.Value;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("UserAuthenticate")]
        public IActionResult CreateToken()
        {
            var model = GetTokenRequest();

            if (model == null)
                return BadRequest();

            var user = _unitOfWork.Repository<User>().FindFirstBy(r => r.Username == model.Username);

            if (user != null && PasswordHash.ValidatePassword(model.Password, user.Password))
            {
                var token = new JwtTokenBuilder()
                                .AddSecurityKey(JwtSecurityKey.Create(_bearerTokenInfo.SecurityKey))
                                .AddSubject(user.Username)
                                .AddIssuer(_bearerTokenInfo.Issuer)
                                .AddAudience(_bearerTokenInfo.Audience)
                                .AddClaim("MembershipId", user.UserId.ToString())
                                .AddExpiry(_bearerTokenInfo.Expiry)
                                .Build();

                return Ok(token.Value);
            }
            return Unauthorized();
        }

        [HttpPost("TerminalAuthenticate")]
        public IActionResult TerminalAuthenticate()
        {
            var model = GetTokenRequest();

            if (model == null)
                return BadRequest("Terminal credentials doesn't exist in the request header");

            var terminal = _unitOfWork.Repository<Terminal>().FindFirstBy(r => r.TerminalCode == model.Username);

            if (terminal == null)
                return BadRequest("Terminal is not found");

            if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return BadRequest("Terminal is not active");

            var terminalDevice = _unitOfWork.Repository<TerminalDevice>().FindFirstBy(r => r.TerminalId == terminal.TerminalId && r.DeviceSerialNo == model.Password);

            if (terminalDevice == null)
                return BadRequest("Terminal Device is not found");

            if (terminalDevice.Status != (int)Enums.Flag.ACTIVE)
                return BadRequest("Terminal Device is not active");

            var token = new JwtTokenBuilder()
                .AddSecurityKey(JwtSecurityKey.Create(_bearerTokenInfo.SecurityKey))
                .AddSubject(terminalDevice.DeviceSerialNo)
                .AddIssuer(_bearerTokenInfo.Issuer)
                .AddAudience(_bearerTokenInfo.Audience)
                .AddClaim(CustomClaimTypes.DeviceId, terminalDevice.TerminalDeviceId.ToString())
                .AddClaim(CustomClaimTypes.DeviceType, ((int)Enums.DeviceType.Android).ToString())
                .AddClaim(CustomClaimTypes.DeviceSerialNo, terminalDevice.DeviceSerialNo)
                .AddClaim(CustomClaimTypes.TerminalCode, terminal.TerminalCode)
                .AddExpiry(_bearerTokenInfo.Expiry)
                .Build();

            return Ok(new TokenModel
            {
                TokenType = _bearerTokenInfo.TokenType,
                AccessToken = token.Value,
                Expires = token.ValidTo,
                ExpiresIn = (long)(token.ValidTo.Subtract(new DateTime(1970, 1, 1))).TotalSeconds
            });
        }

        private TokenRequest GetTokenRequest()
        {
            var authorizationHeader = Request.Headers["Authorization"].FirstOrDefault();

            if (authorizationHeader == null)
                return null;

            var key = authorizationHeader.Split(' ')[1];

            var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(key)).Split(':');

            TokenRequest model = new TokenRequest
            {
                Username = credentials[0],
                Password = credentials[1]
            };
            return model;
        }
    }
}