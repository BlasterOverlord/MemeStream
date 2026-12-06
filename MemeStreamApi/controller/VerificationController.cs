using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MemeStreamApi.data;
using MemeStreamApi.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace MemeStreamApi.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class VerificationController:ControllerBase
    {
        private readonly MemeStreamDbContext _context;
        public VerificationController(MemeStreamDbContext context)
        {
            this._context = context;
        }
        [Authorize]
        [HttpGet("verify")]
        public async Task<IActionResult> Verify()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return Unauthorized("User ID claim not found.");
                }
                var userId = int.Parse(userIdClaim);
                var user = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        u.Image,
                        u.Bio,
                        u.CreatedAt,
                        u.IsEmailVerified,
                        u.LaughScore
                    })
                    .FirstOrDefaultAsync();
                if (user == null)
                {
                    return NotFound("User not found.");
                }

                if (!user.IsEmailVerified)
                {
                    return Unauthorized(new { message = "Email not verified" });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                
                return BadRequest(new {message="Error verifying user."});
            }
        }
        [HttpGet("email-check")]
        public IActionResult isEmailVerified([FromQuery] string email)
        {
            try
            {
                var user=_context.Users.FirstOrDefault(u=>u.Email==email);
                if(user==null)
                {
                    return NotFound("User not found.");
                }
                return Ok(new { email_verified = user.IsEmailVerified });
            }
            catch (Exception ex)
            {
                
                return BadRequest("Error verifying email.");
            }
        }
    }
}