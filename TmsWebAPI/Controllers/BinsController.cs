using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Bins;
using TmsWebAPI.Extensions.Permission;
using TmsWebAPI.Extensions.ResponseData.VBIN;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Bins;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class BinsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public BinsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Bins(DataSourceRequest command, BinSearchModel model)
        {
            var bins = _unitOfWork.BinRepository.GetAllBin(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                issuerId: model.ISSUER_ID,
                acquirerId: model.ACQUIRER_ID,
                brandId: model.BRAND_ID,
                sharedBrandId: model.SHARED_BRAND_ID,
                cardTypeId: model.CARD_TYPE_ID,
                name: model.NAME,
                binNumber: model.BIN_NUMBER,
                status: model.STATUS);

            return Ok(bins.ToGridModel());
        }

        [HttpGet("{id:int}")]
        public IActionResult Bin(int id)
        {
            var bin = _unitOfWork.BinRepository.FindFirstBy(r => r.BinId == id);
            if (bin == null)
                return BadRequest();

            return Ok(bin);
        }

        [HttpPost]
        public IActionResult Create([FromBody] BinEditModel model)
        {
            if (ModelState.IsValid)
            {
                var bin = model.ToEntity();
                _unitOfWork.Repository<Bin>().Add(bin);
                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    PermissionEditModelMappingExtension.AddPermissionDataToPermissonDataRepository(_unitOfWork, model.PERMISSION_DATAS, Enums.ObjectType.BIN, bin.BinId);
                    PermissionEditModelMappingExtension.DeletePermissionDataFromPermissionDataRepository(_unitOfWork, Enums.ObjectType.BIN, bin.BinId);
                    ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VBIN);
                    ResponseDataVBINMappingExtensions.AddResponseDataVBINToResponseDataRepository(_unitOfWork);

                    servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                    return Bin(bin.BinId);
                }
            }
            model.PERMISSION_DATAS = PermissionEditModelMappingExtension.PreparePermissionModel(_unitOfWork, Enums.PermissionType.Permission, Enums.ObjectType.BIN);
            return BadRequest(model);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, BinEditModel model)
        {

            var binEdit = _unitOfWork.Repository<Bin>().FindFirstBy(r => r.BinId == model.BIN_ID);
            if (binEdit == null)
                return BadRequest();

            var bin = model.ToEntity(binEdit);
            _unitOfWork.Repository<Bin>().Edit(bin);
            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                PermissionEditModelMappingExtension.DeletePermissionDataFromPermissionDataRepository(_unitOfWork, Enums.ObjectType.BIN, bin.BinId);
                PermissionEditModelMappingExtension.AddPermissionDataToPermissonDataRepository(_unitOfWork, model.PERMISSION_DATAS, Enums.ObjectType.BIN, bin.BinId);
                ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VBIN);
                ResponseDataVBINMappingExtensions.AddResponseDataVBINToResponseDataRepository(_unitOfWork);
                servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                return Bin(bin.BinId);
            }
            return BadRequest(model);
        }
    }
}