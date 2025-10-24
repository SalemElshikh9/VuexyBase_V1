using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.MenuConfiguration;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.UserShortcut;
using VuexyBase.Application.Application.DTOs;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities;
using VuexyBase.Application.Application.Services;
using VuexyBase.Domain.Enums.Shortcuts;

namespace VuexyBase.Application.Application.Services.Dashboard.UserShortcut
{
    public class UserShortcutService : IUserShortcutService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMenuConfigurationService _menuConfigurationService;
        private readonly IMappingService _mappingService;

        public UserShortcutService(ApplicationDbContext context, IMenuConfigurationService menuConfigurationService, IMappingService mappingService)
        {
            _context = context;
            _menuConfigurationService = menuConfigurationService;
            _mappingService = mappingService;
        }

        public async Task<List<UserShortcutDto>> GetUserShortcutsAsync(string userId)
        {
            var shortcuts = await _context.UserShortcuts
                .Where(s => s.UserId == userId && s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();

            var validShortcuts = new List<UserShortcutDto>();
            
            foreach (var shortcut in shortcuts)
            {
                // Check if the enum values are valid
                if (Enum.IsDefined(typeof(ControllerNames), (int)shortcut.ControllerName) && 
                    Enum.IsDefined(typeof(ActionNames), (int)shortcut.ActionName))
                {
                    validShortcuts.Add(new UserShortcutDto
                    {
                        Id = shortcut.Id,
                        Title = shortcut.Title,
                        Description = shortcut.Description,
                        Url = _mappingService.GetUrl(shortcut.ControllerName, shortcut.ActionName, null),
                        Icon = shortcut.Icon ?? _mappingService.GetIcon(shortcut.ControllerName, shortcut.ActionName),
                        DisplayOrder = shortcut.DisplayOrder,
                        IsActive = shortcut.IsActive,
                        ControllerName = shortcut.ControllerName,
                        ActionName = shortcut.ActionName
                    });
                }
                else
                {
                    // Remove invalid shortcuts
                    _context.UserShortcuts.Remove(shortcut);
                }
            }
            
            if (shortcuts.Count != validShortcuts.Count)
            {
                await _context.SaveChangesAsync();
            }

            return validShortcuts;
        }

        public async Task<UserShortcutDto> AddShortcutAsync(CreateUserShortcutDto dto)
        {
            try
            {
                // Check if user already has this shortcut
                var existingShortcut = await _context.UserShortcuts
                    .FirstOrDefaultAsync(s => s.UserId == dto.UserId && s.ControllerName == dto.ControllerName && s.ActionName == dto.ActionName && s.IsActive);
                
                if (existingShortcut != null)
                    throw new InvalidOperationException("This shortcut already exists");

                // Get the next display order
                var maxOrder = await _context.UserShortcuts
                    .Where(s => s.UserId == dto.UserId)
                    .MaxAsync(s => (int?)s.DisplayOrder) ?? 0;

                var shortcut = new VuexyBase.Domain.Entities.UserShortcut
                {
                    UserId = dto.UserId,
                    ControllerName = dto.ControllerName,
                    ActionName = dto.ActionName,
                    Title = dto.Title ?? _mappingService.GetTitle(dto.ControllerName, dto.ActionName),
                    Description = dto.Description ?? _mappingService.GetDescription(dto.ControllerName, dto.ActionName),
                    Icon = dto.Icon ?? _mappingService.GetIcon(dto.ControllerName, dto.ActionName),
                    DisplayOrder = maxOrder + 1,
                    IsActive = true,
                    CreationDate = DateTime.UtcNow
                };

                _context.UserShortcuts.Add(shortcut);
                await _context.SaveChangesAsync();

                return new UserShortcutDto
                {
                    Id = shortcut.Id,
                    Title = shortcut.Title,
                    Description = shortcut.Description,
                    Url = _mappingService.GetUrl(shortcut.ControllerName, shortcut.ActionName),
                    Icon = shortcut.Icon,
                    DisplayOrder = shortcut.DisplayOrder,
                    IsActive = shortcut.IsActive,
                    ControllerName = shortcut.ControllerName,
                    ActionName = shortcut.ActionName
                };
            }
            catch (Exception ex)
            {
                // Log the exception here if you have logging configured
                throw;
            }
        }

        public async Task<bool> RemoveShortcutAsync(int shortcutId, string userId)
        {
            var shortcut = await _context.UserShortcuts
                .FirstOrDefaultAsync(s => s.Id == shortcutId && s.UserId == userId);

            if (shortcut == null)
                return false;

            _context.UserShortcuts.Remove(shortcut);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateShortcutOrderAsync(List<UpdateShortcutOrderDto> shortcuts)
        {
            try
            {
                foreach (var shortcutDto in shortcuts)
                {
                    var shortcut = await _context.UserShortcuts
                        .FirstOrDefaultAsync(s => s.Id == shortcutDto.Id);

                    if (shortcut != null)
                    {
                        shortcut.DisplayOrder = shortcutDto.DisplayOrder;
                        shortcut.UpdateDate = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<AvailableShortcutDto>> GetAvailableShortcutsAsync(string userId = null)
        {
            var availableShortcuts = _mappingService.GetAvailableShortcuts();
            var result = new List<AvailableShortcutDto>();

            // Get user's current shortcuts if userId is provided
            var userShortcuts = new List<UserShortcutDto>();
            if (!string.IsNullOrEmpty(userId))
            {
                userShortcuts = await GetUserShortcutsAsync(userId);
            }

            foreach (var (controller, action) in availableShortcuts)
            {
                var isSelected = userShortcuts.Any(s => s.ControllerName == controller && s.ActionName == action);
                
                result.Add(new AvailableShortcutDto
                {
                    ControllerName = controller,
                    ActionName = action,
                    Title = _mappingService.GetTitle(controller, action),
                    Description = _mappingService.GetDescription(controller, action),
                    Url = _mappingService.GetUrl(controller, action),
                    Icon = _mappingService.GetIcon(controller, action),
                    IsSelected = isSelected
                });
            }

            return result;
        }

        public async Task<bool> UpdateUserShortcutsAsync(string userId, List<AvailableShortcutDto> selectedShortcuts)
        {
            try
            {
                // Remove all existing shortcuts for the user
                var existingShortcuts = await _context.UserShortcuts
                    .Where(s => s.UserId == userId)
                    .ToListAsync();
                
                _context.UserShortcuts.RemoveRange(existingShortcuts);

                // Add new shortcuts
                for (int i = 0; i < selectedShortcuts.Count; i++)
                {
                    var shortcut = new VuexyBase.Domain.Entities.UserShortcut
                    {
                        UserId = userId,
                        ControllerName = selectedShortcuts[i].ControllerName,
                        ActionName = selectedShortcuts[i].ActionName,
                        Title = selectedShortcuts[i].Title,
                        Description = selectedShortcuts[i].Description,
                        Icon = selectedShortcuts[i].Icon,
                        DisplayOrder = i + 1,
                        IsActive = true,
                        CreationDate = DateTime.UtcNow
                    };
                    
                    _context.UserShortcuts.Add(shortcut);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
