using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.CAPublicKey;
using TmsWebAPI.Extensions.ResponseData.VEMVCAK;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.CAPublicKey;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class CapublickeyController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public CapublickeyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public virtual IActionResult CaPublicKey(DataSourceRequest command, CAPublicKeySearchModel model)
        {
            var caPublicKeys = _unitOfWork.CaPublicKeyRepository.GetAllCAPublicKey(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                name: model.NAME,
                rid: model.CAPK_RID,
                index: model.CAPK_INDEX,
                exponent: model.CAPK_EXPONENT,
                status: model.STATUS);

            return Ok(caPublicKeys.ToGridModel());
        }


        [HttpGet("{id:int}")]
        public IActionResult CaPublicKey(int id)
        {
            var capublickey = _unitOfWork.CaPublicKeyRepository.FindFirstBy(r => r.CaPublicKeysId == id);
            if (capublickey == null)
                return BadRequest();

            return Ok(capublickey);
        }


        [HttpPost]
        public IActionResult Create([FromBody] CAPublicKeyEditModel model)
        {
            if (ModelState.IsValid)
            {
                var capublickey = model.ToEntity();
                _unitOfWork.Repository<CaPublicKeys>().Add(capublickey);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VEMVCAK);
                    ResponseDataVEMVCAKMappingExtensions.AddResponseDataVEMVCAKToResponseDataRepository(_unitOfWork);
                    servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                    return CaPublicKey(capublickey.CaPublicKeysId);
                }

            }
            return BadRequest(model);

        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, CAPublicKeyEditModel model)
        {

            var caPublicKeyEdit = _unitOfWork.Repository<CaPublicKeys>().FindFirstBy(r => r.CaPublicKeysId == model.CA_PUBLIC_KEYS_ID);
            if (caPublicKeyEdit == null)
                return BadRequest();

            var caPublicKey = model.ToEntity(caPublicKeyEdit);
            _unitOfWork.Repository<CaPublicKeys>().Edit(model.ToEntity(caPublicKey));

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VEMVCAK);
                ResponseDataVEMVCAKMappingExtensions.AddResponseDataVEMVCAKToResponseDataRepository(_unitOfWork);
                servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                return CaPublicKey(caPublicKey.CaPublicKeysId);

            }
            return BadRequest(model);

        }
    }
}