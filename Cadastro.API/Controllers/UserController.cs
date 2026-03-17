using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Cadastro.Domain.Entities;

namespace Cadastro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        [HttpPost]
        public IActionResult CreateUser([FromBody] User dto)
        {
            if (dto.Email == null)
            {
                return BadRequest("Name, Email and Password are required");
            }
            if (dto.Password == null)
            {
                return BadRequest("Name, Email and Password are required");
            }
            if (dto.Name == null)
            {
                return BadRequest("Name, Email and Password are required");
            }

            return Ok("User created successfully");
        }

        [HttpPut]
        public IActionResult UpdateUser([FromBody] User dto)
        {
            if (dto.Email == null)
            {
                return BadRequest("Name, Email and Password are required");
            }
            if (dto.Password == null)
            {
                return BadRequest("Name, Email and Password are required");
            }
            if (dto.Name == null)
            {
                return BadRequest("Name, Email and Password are required");
            }

            return Ok("User created successfully");
        }
    }
}
