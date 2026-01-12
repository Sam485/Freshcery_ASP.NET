using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Helpers;
using Freshcery.Data;
using Freshcery.Migrations;
using Freshcery.Models;
using Freshcery.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Freshcery.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public UsersController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(String email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u=>u.Email==email);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // GET: api/Users/panharithkosal51@gmail.com
        [HttpGet("forget/{email}")]
        public async Task<ActionResult<User>> ForgetPass(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return null;
            }
            else
            {
                var verificationCode = RandomNumberGenerator.GetInt32(100000, 999999);
                user.VerificationCode = verificationCode;
                _context.SaveChanges();
                await _emailService.SendVerificationEmailAsync(email, verificationCode.ToString());
                return user;
            }
        }

        [HttpGet("login/{email}/{password}")]
        public async Task<ActionResult<User>> LoginUser(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return NotFound();
            }
            else
            {
                if (Crypto.VerifyHashedPassword(user.Mypassword, password))
                {
                    var verificationCode = RandomNumberGenerator.GetInt32(100000, 999999);
                    user.VerificationCode = verificationCode;
                    _context.SaveChanges();
                    await _emailService.SendVerificationEmailAsync(user.Email.ToString(), verificationCode.ToString());
                    return user;
                }
                else
                {
                    return Unauthorized();
                }
            }
        }

        // PUT: api/Users/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPut("updatepass/{id}/{password}")]
        public async Task<ActionResult> putPassword(int id, String password)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return BadRequest();
            }
            else
            {
                user.Mypassword = Crypto.HashPassword(password);
                await _context.SaveChangesAsync();
                return Ok();
            }
        }

        // POST: api/Users
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            user.Mypassword = Crypto.HashPassword(user.Mypassword);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUser", new { id = user.Id }, user);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

        // SENTEMAIL
        [HttpGet("sentemail/{email}/{code}")]
        public async Task<IActionResult> SentEmail(string email,int code)
        {
            await _emailService.SendVerificationEmailAsync(email, code.ToString());
            return Ok();
        }
    }
}
