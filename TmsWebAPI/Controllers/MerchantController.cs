using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Commission;
using TmsWebAPI.Extensions.ContactInfo;
using TmsWebAPI.Extensions.Merchant;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Merchant;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class MerchantController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public MerchantController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Merchant(DataSourceRequest command, MerchantSearchModel model)
        {
            var merchantDisplayModels = _unitOfWork.MerchantRepository.GetAllMerchantDisplayModel(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                merchantCode: model.MERCHANT_CODE,
                name: model.NAME,
                dba: model.DBA,
                mcg: model.MCG,
                mcc: model.MCC,
                status: model.STATUS);
            return Ok(merchantDisplayModels);
        }

        [HttpGet("{id:int}")]
        public IActionResult Merchant(int id)
        {
            var merchant = _unitOfWork.MerchantRepository.FindFirstBy(r => r.MerchantId == id);
            if (merchant == null)
                return BadRequest();

            return Ok(merchant);
        }

        [HttpPost]
        public IActionResult Create([FromBody] MerchantEditModel model)
        {
            if (ModelState.IsValid)
            {
                var merchant = model.ToEntity();
                _unitOfWork.Repository<Merchant>().Add(merchant);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    ContactInfoEditModelMappingExtensions.AddContactInfoToContactInfoRepository(_unitOfWork, model.CONTACTINFO, Enums.ObjectType.Merchant, Enums.ContactInfoType.General, merchant.MerchantId);
                    CommissionEditModelMappingExtensions.AddCommissionToCommissionRepository(_unitOfWork, model.COMMISSION, Enums.ObjectType.Merchant, merchant.MerchantId);
                    servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);

                    return Merchant(merchant.MerchantId);
                }
            }
            return BadRequest();
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] MerchantEditModel model)
        {

            var merchantModel = _unitOfWork.MerchantRepository.GetMerchantModelByMerchantId(model.MERCHANT_ID);
            if (merchantModel == null)
                return BadRequest();

            var merchant = model.ToEntity(merchantModel.Merchant);
            _unitOfWork.Repository<Merchant>().Edit(merchant);

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                ContactInfoEditModelMappingExtensions.UpdateContactInfoToContactInfoRepository(_unitOfWork, merchantModel.ContactInfo, model.CONTACTINFO, Enums.ObjectType.Merchant, Enums.ContactInfoType.General, merchant.MerchantId);

                Verisoft.Modules.Services.Commission.Model.CommissionModel commissionModel = _unitOfWork.CommissionRepository.GetCommissionModelByObjectTypeIdAndObjectId(Enums.ObjectType.Merchant, model.MERCHANT_ID);
                if (commissionModel != null)
                    CommissionEditModelMappingExtensions.UpdateCommissionToCommissionRepository(_unitOfWork, model.COMMISSION, commissionModel, Enums.ObjectType.Merchant, merchant.MerchantId);

                servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                return Merchant(merchant.MerchantId);

            }
            return BadRequest(model);
        }
    }
}