using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Permission;
using TmsWebAPI.Extensions.PermissionProperty;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Permission;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class OptionController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public OptionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Permission(DataSourceRequest command, PermissionSearchModel model)
        {
            var permissions = _unitOfWork.PermissionRepository.GetAllPermission(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                permissionTypeId: (int)Enums.PermissionType.Option,
                objectTyeId: model.OBJECTTYPE_ID,
                name: model.NAME,
                status: model.STATUS);

            return Ok(permissions);
        }

        [HttpGet("{id:int}")]
        public IActionResult Option(int id)
        {
            var permission = _unitOfWork.PermissionRepository.FindFirstBy(r => r.PermissionId == id);
            if (permission == null)
                return BadRequest();

            return Ok(permission);
        }

        [HttpPost]
        public IActionResult Create([FromBody] PermissionEditModel model)
        {
            if (ModelState.IsValid)
            {
                var permission = model.ToEntity();
                _unitOfWork.Repository<Permission>().Add(permission);

                foreach (var permissionProperty in model.PERMISSION_PROPERTIES)
                {
                    permission.PermissionProperty.Add(permissionProperty.ToEntity());
                }

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Option(permission.PermissionId);
                }
            }
            return BadRequest(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] PermissionEditModel model)
        {
            var permissionEdit = _unitOfWork.Repository<Permission>().FindFirstBy(r => r.PermissionId == model.PERMISSION_ID);
            if (permissionEdit == null)
                return BadRequest();

            var permission = model.ToEntity(permissionEdit);
            _unitOfWork.Repository<Permission>().Edit(permission);

            foreach (var item in model.PERMISSION_PROPERTIES)
            {
                var permissionPropertyEdit = _unitOfWork.Repository<PermissionProperty>().FindFirstBy(r => r.PermissionPropertyId == item.PERMISSION_PROPERTY_ID);
                if (permissionPropertyEdit != null)
                {
                    var permissionProperty = item.ToEntity(permissionPropertyEdit);
                    _unitOfWork.Repository<PermissionProperty>().Edit(permissionProperty);
                }
            }

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Option(permission.PermissionId);
            }
            return BadRequest(model);
        }
        //TODO: GetConstantDetailForObject Metodu?
    }
}