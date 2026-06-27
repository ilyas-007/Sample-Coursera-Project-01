using Microsoft.AspNetCore.Mvc;
using Sample_Coursera_Project_01.Models;
using Sample_Coursera_Project_01.Services;

namespace Sample_Coursera_Project_01.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _service.GetById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                return BadRequest("Name and Email are required.");
            }

            _service.Add(user);

            return Ok("User added successfully.");
        }
    }
}