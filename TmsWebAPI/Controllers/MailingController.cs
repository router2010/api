using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Log;
using TmsWebAPI.Models.Log;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    //[Authorize]
    public class MailingController: BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public MailingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public virtual ActionResult LogList(DataSourceRequest command, LogSearchModel model)
        {
            var logs = _unitOfWork.LogRepository.GetAllLog(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                message: model.MESSAGE,
                level: model.LEVEL);

            return Ok(logs.ToGridModel());

        }
    }
}