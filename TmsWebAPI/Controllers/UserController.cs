using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TmsWebAPI.Extensions.User;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.User;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
       
        public UserController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;       
        }

        [HttpGet]
        public IActionResult Users(DataSourceRequest command, UserSearchModel model)
        {
            var users = _unitOfWork.UserRepository.GetAllUser(
               pageIndex: command.Page - 1,
               pageSize: command.PageSize,
               name: model.NAME,
               surname: model.SURNAME,
               username: model.USERNAME,
               email: model.EMAIL,
               userTypeId: model.USERTYPE_ID,
               status: model.STATUS);

            return Ok(users);
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(200, Type = typeof(Acquirer))]
        [ProducesResponseType(404)]
        public IActionResult Users(int id)
        {
            var user = _unitOfWork.UserRepository.FindFirstBy(r => r.UserId == id);
            if (user == null)
                return BadRequest();

            return Ok(user);
        }

        [HttpPost]
        [ProducesResponseType(201, Type = typeof(Acquirer))]
        [ProducesResponseType(400)]
        public IActionResult Create([FromBody] UserEditModel model)
        {
            if (ModelState.IsValid)
            {
                var user = model.ToEntity();
                _unitOfWork.Repository<User>().Add(user);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Users(user.UserId);
                }
            }
            return BadRequest(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UserEditModel model)
        {

            var userEdit = _unitOfWork.Repository<User>().FindFirstBy(r => r.UserId == model.USER_ID);
            if (userEdit == null)
                return BadRequest();

            var user = model.ToEntity(userEdit);
            _unitOfWork.Repository<User>().Edit(user);
            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Users(user.UserId);
            }
            return BadRequest(model);
        }
    }
}