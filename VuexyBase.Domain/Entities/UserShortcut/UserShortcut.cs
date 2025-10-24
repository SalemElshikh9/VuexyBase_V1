using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Validations;
using VuexyBase.Domain.Enums.Shortcuts;

namespace VuexyBase.Domain.Entities
{
    public class UserShortcut : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        
        // Replace URL with enum-based approach
        public ControllerNames ControllerName { get; set; }
        public ActionNames ActionName { get; set; }
        
        // Keep Url as computed property for backward compatibility
        [NotMapped]
        public string Url => GetUrlFromEnums();
        
        public string? Icon { get; set; } // Icon class or SVG
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationDbUser User { get; set; }

        // Override BaseEntity properties to make them optional for UserShortcut
        public new string NameAr { get; set; } = string.Empty;
        public new string NameEn { get; set; } = string.Empty;

        private string GetUrlFromEnums()
        {
            // This will be handled by the service layer
            return string.Empty;
        }
    }
}