using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.EmvProfile;
using TmsWebAPI.Extensions.ResponseData.VEMVCON;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.EmvProfile;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class EmvProfileController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public EmvProfileController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult EmvProfile(DataSourceRequest command, EmvProfileSearchModel model)
        {
            var emvProfiles = _unitOfWork.EmvProfileRepository.GetAllEMVProfile(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                name: model.NAME,
                status: model.STATUS);

            return Ok(emvProfiles);
        }

        [HttpGet("{id:int}")]
        public IActionResult EmvProfile(int id)
        {
            var emvProfile = _unitOfWork.EmvProfileRepository.FindFirstBy(r => r.EmvProfileId == id);
            if (emvProfile == null)
                return BadRequest();

            return Ok(emvProfile);
        }

        [HttpPost]
        public IActionResult Create([FromBody] EmvProfileEditModel model)
        {
            if (ModelState.IsValid)
            {
                var emvprofile = model.ToEntity();
                _unitOfWork.Repository<EmvProfile>().Add(emvprofile);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VEMVCON);
                    ResponseDataVEMVCONMappingExtensions.AddResponseDataVEMVCONToResponseDataRepository(_unitOfWork);
                    servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                    return EmvProfile(emvprofile.EmvProfileId);
                }
            }
            return BadRequest(model);
        }


        [HttpPut]
        public IActionResult Edit(int id, [FromBody] EmvProfileEditModel model)
        {

            var emvProfileEdit = _unitOfWork.Repository<EmvProfile>().FindFirstBy(r => r.EmvProfileId == model.EMV_PROFILE_ID);
            if (emvProfileEdit != null)
                return BadRequest();

            var emvProfile = model.ToEntity(emvProfileEdit);
            _unitOfWork.Repository<EmvProfile>().Edit(model.ToEntity(emvProfileEdit));

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VEMVCON);
                ResponseDataVEMVCONMappingExtensions.AddResponseDataVEMVCONToResponseDataRepository(_unitOfWork);
                servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                return EmvProfile(emvProfile.EmvProfileId);
            }
            return BadRequest();
        }


    }
}