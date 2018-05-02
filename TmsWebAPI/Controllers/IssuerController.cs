using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Models.Issuer;
using Verisoft.Applications.BackOffice.Extensions.Issuer;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class IssuerController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public IssuerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Issuer(DataSourceRequest command, IssuerSearchModel model)
        {
            var issuers = _unitOfWork.IssuerRepository.GetAllIssuer(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                name: model.NAME,
                displayName: model.DISPLAY_NAME,
                shortName: model.SHORT_NAME,
                issuerCode: model.ISSUER_CODE,
                status: model.STATUS);

            return Ok(issuers);
        }


        [HttpGet("{id:int}")]
        public IActionResult Issuer(int id)
        {
            var issuer = _unitOfWork.IssuerRepository.FindFirstBy(r => r.IssuerId == id);
            if (issuer == null)
                return BadRequest();

            return Ok(issuer);
        }


        [HttpPost]
        public IActionResult Create([FromBody] IssuerEditModel model)
        {
            if (ModelState.IsValid)
            {
                var issuer = model.ToEntity();
                _unitOfWork.Repository<Issuer>().Add(issuer);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Issuer(issuer.IssuerId);
                }
            }
            return BadRequest(model);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody]IssuerEditModel model)
        {
            var issuerEdit = _unitOfWork.Repository<Issuer>().FindFirstBy(r => r.IssuerId == model.ISSUER_ID);
            if (issuerEdit == null)
                return BadRequest();

            var issuer = model.ToEntity(issuerEdit);
            _unitOfWork.Repository<Issuer>().Edit(model.ToEntity(issuer));

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Issuer(issuer.InsertuserId);
            }
            return BadRequest();
        }
    }
}