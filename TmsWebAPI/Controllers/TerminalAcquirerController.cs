using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Commission;
using TmsWebAPI.Extensions.Permission;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.Applications.BackOffice.Extensions.ResponseData.VTERM;
using Verisoft.Applications.BackOffice.Extensions.TerminalAcquirerMap;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.TerminalAcquirer;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class TerminalAcquirerController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public TerminalAcquirerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult TerminalAcquirer(int terminalId, DataSourceRequest command)
        {
            var terminalsAcquirerMaps = _unitOfWork.TerminalAcquirerRepository.GetAllTerminalAcquirer(
               pageIndex: command.Page - 1,
               pageSize: command.PageSize,
               terminalId: terminalId);

            return Ok(terminalsAcquirerMaps);
        }

        [HttpGet("{id:int}")]
        public IActionResult TerminalAcquirer(int id)
        {
            var terminalsAcquirerMaps = _unitOfWork.TerminalAcquirerRepository.FindFirstBy(r => r.TerminalAcquirerMapId == id);
            if (terminalsAcquirerMaps == null)
                return BadRequest();

            return Ok(terminalsAcquirerMaps);
        }

        [HttpPost]
        public IActionResult Create(TerminalAcquirerEditModel model)
        {
            if (ModelState.IsValid)
            {
                var terminalAcquirerMap = model.ToEntity();
                _unitOfWork.Repository<TerminalAcquirerMap>().Add(terminalAcquirerMap);
                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    PermissionEditModelMappingExtension.AddPermissionDataToPermissonDataRepository(_unitOfWork, model.PERMISSION_DATAS, Enums.ObjectType.TerminalAcquirer, terminalAcquirerMap.TerminalAcquirerMapId);
                    ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VTERM, terminalAcquirerMap.TerminalId);
                    ResponseDataVTermMappingExtensions.AddResponseDataVTERMToResponseDataRepository(_unitOfWork, terminalAcquirerMap);
                    servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                    return TerminalAcquirer(terminalAcquirerMap.TerminalAcquirerMapId);
                }
            }
            return BadRequest(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(TerminalAcquirerEditModel model)
        {
            var terminalAcquirerMapEdit = _unitOfWork.Repository<TerminalAcquirerMap>().FindFirstBy(r => r.TerminalAcquirerMapId == model.TERMINAL_ACQUIRER_MAP_ID);
            if (terminalAcquirerMapEdit == null)
                return BadRequest();

            var terminalAcquirerMap = model.ToEntity(terminalAcquirerMapEdit);
            _unitOfWork.Repository<TerminalAcquirerMap>().Edit(terminalAcquirerMap);
            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                Verisoft.Modules.Services.Commission.Model.CommissionModel commissionModel = _unitOfWork.CommissionRepository.GetCommissionModelByObjectTypeIdAndObjectId(Enums.ObjectType.TerminalAcquirer, terminalAcquirerMap.TerminalAcquirerMapId);
                if (commissionModel != null)
                    CommissionEditModelMappingExtensions.UpdateCommissionToCommissionRepository(_unitOfWork, model.COMMISSION, commissionModel, Enums.ObjectType.TerminalAcquirer, terminalAcquirerMap.TerminalAcquirerMapId);

                PermissionEditModelMappingExtension.DeletePermissionDataFromPermissionDataRepository(_unitOfWork, Enums.ObjectType.TerminalAcquirer, terminalAcquirerMap.TerminalAcquirerMapId);
                PermissionEditModelMappingExtension.AddPermissionDataToPermissonDataRepository(_unitOfWork, model.PERMISSION_DATAS, Enums.ObjectType.TerminalAcquirer, terminalAcquirerMap.TerminalAcquirerMapId);

                ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VTERM, terminalAcquirerMap.TerminalId);
                ResponseDataVTermMappingExtensions.AddResponseDataVTERMToResponseDataRepository(_unitOfWork, terminalAcquirerMap);

                servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                return TerminalAcquirer(terminalAcquirerMap.TerminalAcquirerMapId);
            }
            return BadRequest();
        }


    }
}