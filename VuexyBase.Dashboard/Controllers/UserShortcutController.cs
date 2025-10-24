using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.UserShortcut;
using VuexyBase.Application.Application.DTOs;
using VuexyBase.Domain.Entities.Identities;

namespace VuexyBase.Dashboard.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserShortcutController : ControllerBase
    {
        private readonly IUserShortcutService _shortcutService;
        private readonly UserManager<ApplicationDbUser> _userManager;

        public UserShortcutController(IUserShortcutService shortcutService, UserManager<ApplicationDbUser> userManager)
        {
            _shortcutService = shortcutService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserShortcuts()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var shortcuts = await _shortcutService.GetUserShortcutsAsync(userId);
            return Ok(shortcuts);
        }

        [HttpPost]
        public async Task<IActionResult> AddShortcut([FromBody] CreateUserShortcutDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                dto.UserId = userId;
                var result = await _shortcutService.AddShortcutAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { error = "An error occurred while adding the shortcut", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveShortcut(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _shortcutService.RemoveShortcutAsync(id, userId);
            if (!result)
                return NotFound();

            return Ok(new { success = true });
        }

        [HttpPut("order")]
        public async Task<IActionResult> UpdateShortcutOrder([FromBody] List<UpdateShortcutOrderDto> shortcuts)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _shortcutService.UpdateShortcutOrderAsync(shortcuts);
            if (!result)
                return BadRequest();

            return Ok(new { success = true });
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableShortcuts()
        {
            var userId = _userManager.GetUserId(User);
            var shortcuts = await _shortcutService.GetAvailableShortcutsAsync(userId);
            return Ok(shortcuts);
        }

        [HttpPut("bulk-update")]
        public async Task<IActionResult> UpdateUserShortcuts([FromBody] BulkUpdateShortcutsDto dto)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result = await _shortcutService.UpdateUserShortcutsAsync(userId, dto.SelectedShortcuts);
                if (!result)
                    return BadRequest();

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while updating shortcuts", details = ex.Message });
            }
        }
    }
}
