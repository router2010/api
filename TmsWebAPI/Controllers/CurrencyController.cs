using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Currency;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Currency;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class CurrencyController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public CurrencyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Currency(DataSourceRequest command, CurrencySearchModel model)
        {
            var currencies = _unitOfWork.CurrencyRepository.GetAllCurrency(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                name: model.NAME,
                alphebeticCode: model.ALPHABETICCODE,
                numericCode: model.NUMERICCODE,
                status: model.STATUS);

            return Ok(currencies);
        }


        [HttpGet("{id:int}")]
        public IActionResult Currency(int id)
        {
            var currency = _unitOfWork.CurrencyRepository.FindFirstBy(r => r.CurrencyId == id);
            if (currency == null)
                return BadRequest();

            return Ok(currency);
        }


        [HttpPost]
        public IActionResult Create([FromBody] CurrencyEditModel model)
        {
            if (ModelState.IsValid)
            {
                var currency = model.ToEntity();
                _unitOfWork.Repository<Currency>().Add(currency);
                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Currency(currency.CurrencyId);
                }
            }
            return BadRequest(model);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] CurrencyEditModel model)
        {
            var currencyEdit = _unitOfWork.Repository<Currency>().FindFirstBy(r => r.CurrencyId == model.CURRENCY_ID);
            if (currencyEdit == null)
                return BadRequest();

            var currency = model.ToEntity(currencyEdit);
            _unitOfWork.Repository<Currency>().Edit(model.ToEntity(currencyEdit));

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Currency(currency.CurrencyId);
            }
            return BadRequest(model);
        }
    }
}