using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Commission;
using TmsWebAPI.Extensions.ContactInfo;
using TmsWebAPI.Extensions.Permission;
using TmsWebAPI.Extensions.ResponseData.VCOM;
using TmsWebAPI.Extensions.ResponseData.VEOD;
using TmsWebAPI.Extensions.Terminal;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Terminal;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]/")]
    [Authorize]
    public class TerminalController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public TerminalController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Terminal(DataSourceRequest command, TerminalSearchModel model)
        {
            var terminals = _unitOfWork.TerminalRepository.GetAllTerminal(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                terminalCode: model.TERMINAL_CODE,
                serialNo: model.SERIAL_NO,
                merchantId: model.MERCHANT_ID,
                storeNo: model.STORE_NO,
                ecrNo: model.ECR_NO,
                status: model.STATUS);
            
            return Ok(terminals);
        }

        [HttpGet("{id:int}")]
        public IActionResult Terminal( int id)
        {
            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalId == id);
            if (terminal == null)
                return BadRequest();

            return Ok(terminal);
        }

        [HttpPost]
        public IActionResult Create([FromBody] TerminalEditModel model)
        {
            if (ModelState.IsValid)
            {
                var terminal = model.ToEntity();
                _unitOfWork.Repository<Terminal>().Add(terminal);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    ContactInfoEditModelMappingExtensions.AddContactInfoToContactInfoRepository(_unitOfWork, model.CONTACTINFO, Enums.ObjectType.Terminal, Enums.ContactInfoType.General, terminal.TerminalId);
                    CommissionEditModelMappingExtensions.AddCommissionToCommissionRepository(_unitOfWork, model.COMMISSION, Enums.ObjectType.Terminal, terminal.TerminalId);
                    PermissionEditModelMappingExtension.AddPermissionDataToPermissonDataRepository(_unitOfWork, model.OPTION_DATAS, Enums.ObjectType.Terminal, terminal.TerminalId);
                    ResponseDataVEODMappingExtensions.AddResponseDataVEODToResponseDataRepository(_unitOfWork, terminal);
                    ResponseDataVCOMMappingExtensions.AddResponseDataVCOMToResponseDataRepository(_unitOfWork, terminal);
                    servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                    return Terminal(terminal.TerminalId);
                }
            }
            return BadRequest(model);
        }

        [HttpPut]
        public IActionResult Update(int id, [FromBody] TerminalEditModel model)
        {

            var terminalModel = _unitOfWork.TerminalRepository.GetTerminalModelByTerminalId(model.TERMINAL_ID);
            if (terminalModel == null)
                return BadRequest();

            var terminal = model.ToEntity(terminalModel.Terminal);
            _unitOfWork.Repository<Terminal>().Edit(terminal);

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                ContactInfoEditModelMappingExtensions.UpdateContactInfoToContactInfoRepository(_unitOfWork, terminalModel.ContactInfo, model.CONTACTINFO, Enums.ObjectType.Terminal, Enums.ContactInfoType.General, terminal.TerminalId);
                Verisoft.Modules.Services.Commission.Model.CommissionModel commissionModel = _unitOfWork.CommissionRepository.GetCommissionModelByObjectTypeIdAndObjectId(Enums.ObjectType.Terminal, terminal.TerminalId);
                if (commissionModel != null)
                    CommissionEditModelMappingExtensions.UpdateCommissionToCommissionRepository(_unitOfWork, model.COMMISSION, commissionModel, Enums.ObjectType.Terminal, terminal.TerminalId);

                PermissionEditModelMappingExtension.DeletePermissionDataFromPermissionDataRepository(_unitOfWork, Enums.ObjectType.Terminal, terminal.TerminalId);
                PermissionEditModelMappingExtension.AddPermissionDataToPermissonDataRepository(_unitOfWork, model.OPTION_DATAS, Enums.ObjectType.Terminal, terminal.TerminalId);

                #region VEOD

                ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VEOD, terminal.TerminalId);
                ResponseDataVEODMappingExtensions.AddResponseDataVEODToResponseDataRepository(_unitOfWork, terminal);

                #endregion

                #region VCOM

                ResponseDataMappingExtensions.DeleteResponseDataToResponseDataRepository(_unitOfWork, Enums.TableType.VCOM, terminal.TerminalId);
                ResponseDataVCOMMappingExtensions.AddResponseDataVCOMToResponseDataRepository(_unitOfWork, terminal);

                #endregion

                servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                return Terminal(terminal.TerminalId);
            }
            return BadRequest(model);
        }
    }


}
