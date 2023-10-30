using System;
using System.Linq;
using CommonTypes;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Models.VTermModel;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class TerminalDeviceStatusController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public TerminalDeviceStatusController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult GetTerminalDevice(string terminalCode, string serialNo, int deviceType, string deviceSerialNo, int tableId)
        {
            Terminal terminal;

            terminal = _unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNoStatus(terminalCode, serialNo, (int)Enums.Flag.ACTIVE);

            if (terminal == null)
            {
                terminal = _unitOfWork.TerminalRepository.GetTerminalByTerminalCodeAndSerialNoStatus(terminalCode, serialNo, (int)Enums.Flag.ANY);
            }

            if (terminal == null)
            {
                return NotFound("Terminal is not found");
            }

            var terminalContactInfo = _unitOfWork.Repository<Contactinfo>().FindFirstBy(r => r.ObjectId == terminal.TerminalId && r.ObjecttypeId == (int)Enums.ObjectType.Terminal);

            var terminalDevice = terminal.TerminalDevice.Where(x => x.DeviceType == deviceType && x.DeviceSerialNo == deviceSerialNo && x.TerminalId == terminal.TerminalId).FirstOrDefault();

            if (terminalDevice == null && terminal.Status == (int)Enums.Flag.ACTIVE)
            {
                terminal.TerminalDevice.Add(new TerminalDevice
                {
                    DeviceSerialNo = deviceSerialNo,
                    DeviceType = deviceType,
                    Insertdate = DateTime.Now,
                    Status = (int)Enums.Flag.ACTIVE,
                });

                _unitOfWork.Commit(3); //TODO: UserID dinamik yapılacak.
            }

            var constant = _unitOfWork.ConstantRepository.FindFirstBy(r => r.ConstantId == terminal.Status && r.ConstantName == Verisoft.CommonModules.CommonTypes.Constant.Flag);


            VTermModelStatus vtermModel = new VTermModelStatus
            {
                RFU = "3132333435363738",
                BATCHNO = string.IsNullOrEmpty(terminal.Bat) ? "000000" : terminal.Bat.PadLeft(6, '0'),
                STAN = string.IsNullOrEmpty(terminal.Stan) ? "000000" : terminal.Stan.PadLeft(6, '0'),
                EMAIL = terminalContactInfo?.Email,
                POST_CODE = terminalContactInfo?.Postcode,
                LAST_EOD_DATE = terminal.LastEodDate,
                STATUS = constant == null ? "U;UNKNOWN" : constant.ConstantValue + ";" + constant.ConstantDisplay
            };

            if (terminal.TerminalAcquirerMap.Any())
            {
                foreach (var item in terminal.TerminalAcquirerMap)
                {
                    vtermModel.TerminalAcquirerModels.Add(new TerminalAcquirerModel
                    {
                        TERMINAL_ACQUIRER_MAP_ID = item.TerminalAcquirerMapId,
                        ACQUIRER_ID = item.AcquirerId,
                        ACQUIRER_NAME = item.Acquirer.Name,
                        ACQUIRER_TERMINAL_CODE = item.AcquirerTerminalCode,
                        ACQUIRER_MERCHANT_NO = item.AcquirerMerchantNo,
                        BRAND_SHARE = item.BrandShare,
                        ACQUIRER_SHORT_NAME = item.Acquirer.ShortName,
                        RECEIPT_CODE = item.ReceiptCode,
                        MERCHANT_SLIP_NAME = item.MerchantSlipName,
                        MERCHANT_SLIP_ADDRESS = item.MerchantSlipAddress,
                        MERCHANT_CITY = item.MerchantCity,
                        MERCHANT_PHONE = item.MerchantPhone,
                        MCC = item.Mcc,
                        TCC = item.Tcc,
                        TERMINAL_SUPPORT_PHONE = item.TerminalSupportPhone,
                        TERMINAL_AUTORISATION_PHONE = item.TerminalAutorisationPhone,
                        SSN = item.SocialSecurityNumber,
                        TAX_NUMBER = item.Taxnumber,
                        TAX_OFFICE = item.Taxoffice,
                        RFU = item.Rfu,
                        DOKTOR_POS_KDV_ORANI = item.DoktorPosKdvOrani,
                        DOKTOR_POS_STOPAJ_ORANI = item.DoktorPosStopajOrani,
                        OFFLINE_SURCHARGE_ORANI = item.OfflineSurchargeOrani,
                        DEFAULT_CURRENCY = item.DefaultCurrency,
                    });
                }
            }
            return Ok(vtermModel);
        }


    }
}