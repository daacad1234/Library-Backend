using Microsoft.AspNetCore.Mvc;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public MembersController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllMembers()
        {
            try
            {
                return Ok(_context.Members.ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            try
            {
                Member? member = _context.Members.FirstOrDefault(m => m.MemberId == id);

                if (member == null)
                    return NotFound($"No member found with ID {id}");

                return Ok(member);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddMember([FromBody] Member newMember)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(newMember.Name) ||
                    string.IsNullOrWhiteSpace(newMember.Email))
                {
                    return BadRequest("Name and Email are required.");
                }

                _context.Members.Add(newMember);
                _context.SaveChanges();

                return Ok("Member added successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMember(int id, [FromBody] Member updatedMember)
        {
            try
            {
                Member? member = _context.Members.Find(id);

                if (member == null)
                    return NotFound($"No member found with ID {id}");

                member.Name = updatedMember.Name;
                member.Email = updatedMember.Email;
                member.Phone = updatedMember.Phone;

                _context.SaveChanges();

                return Ok("Member updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMember(int id)
        {
            try
            {
                Member? member = _context.Members.Find(id);

                if (member == null)
                    return NotFound($"No member found with ID {id}");

                _context.Members.Remove(member);
                _context.SaveChanges();

                return Ok("Member deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}