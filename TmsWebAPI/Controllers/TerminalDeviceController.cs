using System;
using System.Linq;
using CommonTypes;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Models.VTermModel;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class TerminalDeviceController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public TerminalDeviceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult GetTerminalDevice(string terminalCode, string serialNo, int deviceType, string deviceSerialNo, int tableId)
        {
            var terminal = _unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNo(terminalCode, serialNo);

            if (terminal == null)
                return Ok("No Active Terminal");

            var terminalDevice = terminal.TerminalDevice.Where(x => x.DeviceType == deviceType && x.DeviceSerialNo == deviceSerialNo).FirstOrDefault();

            if (terminalDevice != null && terminalDevice.Status != (int)Enums.Flag.ACTIVE)
                return BadRequest();

            else if (terminalDevice == null)
            {
                // terminaldevice database e kaydedilecek.
                terminal.TerminalDevice.Add(new Verisoft.EntityLibrary.Model.TerminalDevice
                {
                    DeviceSerialNo = deviceSerialNo,
                    DeviceType = deviceType,
                    Insertdate = DateTime.Now,
                    Status = (int)Enums.Flag.ACTIVE,
                });

                _unitOfWork.Commit(3); //TODO: UserID dinamik yapılacak.
            }


            var terminalAcquirerMaps = terminal.TerminalAcquirerMap.Where(x => x.Status == (int)Enums.TerminalAcquirerStatus.Active).ToList();

            VTermModel vtermModel = new VTermModel
            {
                RFU = "3132333435363738",
                BATCHNO = string.IsNullOrEmpty(terminal.Bat) ? "000000" : terminal.Bat.PadLeft(6, '0'),
                STAN = string.IsNullOrEmpty(terminal.Stan) ? "000000" : terminal.Stan.PadLeft(6, '0'),
            };

            foreach (var item in terminalAcquirerMaps)
            {
                vtermModel.TerminalAcquirerModels.Add(new TerminalAcquirerModel
                {
                    TERMINAL_ACQUIRER_MAP_ID = item.TerminalAcquirerMapId,
                    ACQUIRER_ID = item.AcquirerId,
                    ACQUIRER_NAME = item.Acquirer.Name,
                    ACQUIRER_TERMINAL_CODE = item.AcquirerTerminalCode,
                    ACQUIRER_MERCHANT_NO= item.AcquirerMerchantNo,
                    BRAND_SHARE = item.BrandShare,
                    ACQUIRER_SHORT_NAME = item.Acquirer.ShortName,
                    RECEIPT_CODE = item.ReceiptCode,
                    MERCHANT_SLIP_NAME = item.MerchantSlipName,
                    MERCHANT_SLIP_ADDRESS = item.MerchantSlipAddress,
                    MERCHANT_CITY = item.MerchantCity,
                    MERCHANT_PHONE=item.MerchantPhone,
                    MCC = item.Mcc,
                    TCC=item.Tcc,
                    TERMINAL_SUPPORT_PHONE = item.TerminalSupportPhone,
                    TERMINAL_AUTORISATION_PHONE = item.TerminalAutorisationPhone,
                    SSN = item.SocialSecurityNumber,
                    TAX_NUMBER = item.Taxnumber,
                    TAX_OFFICE = item.Taxoffice,
                    RFU = item.Rfu,
                    DOKTOR_POS_KDV_ORANI= item.DoktorPosKdvOrani,
                    DOKTOR_POS_STOPAJ_ORANI=item.DoktorPosStopajOrani,
                    OFFLINE_SURCHARGE_ORANI=item.OfflineSurchargeOrani,
                    DEFAULT_CURRENCY = item.DefaultCurrency,
                });
            }
            return Ok(vtermModel);
        }
    }
}