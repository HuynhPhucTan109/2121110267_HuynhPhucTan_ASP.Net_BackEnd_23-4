using System;
using System.Linq;
using System.Threading.Tasks;
using BackendASP.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendASP.Model;

namespace BackendASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DataBaseContext _context;

        public UserController(DataBaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            var users = await _context.Users
                                  .Select(c => new UserDto
                                  {
                                      Id = c.Id,
                                      Name = c.Name,
                                      Username = c.Username,
                                      PhoneNumber = c.PhoneNumber,
                                      Email = c.Email,
                                      Address = c.Address,
                                      Password = c.Password,
                                  })
                                  .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<List<UserDto>>> GetUser(int id)
        {
            var user = await _context.Users
                                  .Where(c => c.Id == id)
                                  .Select(c => new UserDto
                                  {
                                      Id = c.Id,
                                      Name = c.Name,
                                      Username = c.Username,
                                      PhoneNumber = c.PhoneNumber,
                                      Email = c.Email,
                                      Address = c.Address,
                                      Password = c.Password,
                                  })
                                  .FirstOrDefaultAsync();
            if (user == null)
            {
                return NotFound("User not found.");
            }
            return Ok(user);
        }

        [HttpPost]
        [HttpPost]
        public async Task<ActionResult<UserDto>> AddUser(UserDto userDto)
        {
            var user = new User
            {
                Name = userDto.Name,
                Username = userDto.Username,
                PhoneNumber = userDto.PhoneNumber,
                Email = userDto.Email,
                Password = userDto.Password,
                Address = userDto.Address,
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Sau khi thêm thành công, cập nhật lại Id của UserDto
            userDto.Id = user.Id;

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, userDto);
        }
        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(int id, UserDto userDto)
        {
            if (id != userDto.Id)
            {
                return BadRequest("User ID mismatch.");
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // Cập nhật thông tin của người dùng từ dữ liệu mới được cung cấp trong userDto
            user.Name = userDto.Name;
            user.Username = userDto.Username;
            user.PhoneNumber = userDto.PhoneNumber;
            user.Email = userDto.Email;
            user.Address = userDto.Address;
            user.Password = userDto.Password;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound("User not found.");
                }
                else
                {
                    throw;
                }
            }

            // Trả về thông tin người dùng đã cập nhật sau khi lưu vào cơ sở dữ liệu
            return Ok(new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Username = user.Username,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                Address = user.Address,
                Password = user.Password
            });
        }

      




        [HttpDelete("{id}")]
        public async Task<ActionResult<UserDto>> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/User/Register
        [HttpPost("Register")]
        public async Task<ActionResult> Register(User user)
        {
            try
            {
                // Kiểm tra xem username đã tồn tại chưa
                if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                {
                    return BadRequest("Username is already taken");
                }

                // Kiểm tra xem email đã tồn tại chưa
                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                {
                    return BadRequest("Email is already registered");
                }

                // Sau khi kiểm tra, thêm người dùng mới vào cơ sở dữ liệu
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok("User registered successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Failed to register user");
            }
        }
        [HttpPost("Login")]
        public async Task<ActionResult> Login(User user)
        {
            try
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == user.Username && u.Password == user.Password);
                if (existingUser == null)
                {
                    return Unauthorized("Invalid username or password");
                }

                // Perform authentication logic here

                return Ok("Login successful");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to login");
            }
        }
    }
}
