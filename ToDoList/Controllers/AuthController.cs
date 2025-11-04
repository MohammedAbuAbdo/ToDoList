using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ToDoList.Controllers
{
    

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TaksDbcontext _context;
        private readonly IConfiguration _config;
        public AuthController(TaksDbcontext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("Regitration")]
        public async Task <IActionResult> Registraion(RegistrationDTO Input)
        {
            try
            {
                if(_context.Users.any(x => x.Email == Input.Email && x.Password ==Input.Password))
                {
                    return BadRequest("User already exists");
                }
                User user = new User();
                user.UserName = Input.UserName;
                user.Email = Input.Email;
                user.Password = Input.Password;
                _context.Users.AddAsync(user);
                _context.SaveChangesAsync();

                var result =_context.Users.Where(u => u.Email == Input.Email && u.Password == Input.Password).FirstOrDefault();
                if (result.Id == 0)
                {
                    return BadRequest("Registration failed");
                }

                return Ok(user);
            }

            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public async Task <IActionResult> SignUp(Class h)
        {

        }
    }

}
