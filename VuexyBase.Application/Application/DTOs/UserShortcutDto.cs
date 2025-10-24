using System.ComponentModel.DataAnnotations;
using VuexyBase.Domain.Enums.Shortcuts;

namespace VuexyBase.Application.Application.DTOs
{
    public class UserShortcutDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public ControllerNames ControllerName { get; set; }
        public ActionNames ActionName { get; set; }
    }

    public class CreateUserShortcutDto
    {
        // Make UserId nullable since it's set by the server, not the client
        public string? UserId { get; set; }
        
        [Required(ErrorMessage = "Controller name is required")]
        public ControllerNames ControllerName { get; set; }
        
        [Required(ErrorMessage = "Action name is required")]
        public ActionNames ActionName { get; set; }
        
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string? Title { get; set; }
        
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string? Description { get; set; }
        
        [StringLength(1000, ErrorMessage = "Icon cannot exceed 1000 characters")]
        public string? Icon { get; set; }
    }

    public class UpdateShortcutOrderDto
    {
        public int Id { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class AvailableShortcutDto
    {
        public ControllerNames ControllerName { get; set; }
        public ActionNames ActionName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        public bool IsSelected { get; set; }
    }

    public class BulkUpdateShortcutsDto
    {
        public List<AvailableShortcutDto> SelectedShortcuts { get; set; } = new();
    }
}
