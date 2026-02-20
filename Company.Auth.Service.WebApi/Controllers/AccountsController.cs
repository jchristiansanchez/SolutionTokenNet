using Asp.Versioning;
using Company.Auth.Application.Common;
using Company.Auth.Application.UseCases;
using Company.Auth.Application.UseCases.Dtos.Rol;
using Company.Auth.Application.UseCases.Dtos.User;
using Company.Auth.Cross.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Company.Auth.Service.WebApi.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0", Deprecated = false)]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "Policy-Admin")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountApplication _accountApplication;
        public AccountsController(IAccountApplication accountApplication)
        {
            _accountApplication = accountApplication;
        }

        [HttpGet("GetUserById/{id:int}", Name = "GetUserById")]
        public async Task<ActionResult<ResponseT<UserDto>>> GetUserById(int id)
        {
            var response = await _accountApplication.GetUserById(id);
            return response;
        }
        [HttpPost("PostUser")]
        public async Task<ActionResult> PostUser([FromBody] CreateUserDto userDTO)
        {
            if (userDTO == null)
                return BadRequest();

            var response = await _accountApplication.InsertUserAsync(userDTO);


            return BadRequest(response);
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult<ResponseT<UserTokenDto>>> Login([FromBody] ValidateUserDto userDTO)
        {
            var response = await _accountApplication.Login(userDTO);

            return response;
        }

        [HttpPost("PostRol")]
        public async Task<ActionResult<ResponseT<int>>> PostRol(CreateRolDto createRolDto)
        {
            if (createRolDto == null)
                return BadRequest();

            var response = await _accountApplication.InsertRolAsync(createRolDto);

            return response;

        }

        [HttpPost("PostUserListRol")]
        public async Task<ActionResult> PostUserListRol(CreateUserRolDto createUserRolDto)
        {
            if (createUserRolDto == null)
                return BadRequest();

            var response = await _accountApplication.InsertUserListRolAsync(createUserRolDto);

            return Ok(response);

        }

        [HttpGet("GetAllRol")]
        public async Task<ActionResult> GetAllRol()
        {
            var response = await _accountApplication.GetAllRol();
            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response.Message);
        }
    }
}
