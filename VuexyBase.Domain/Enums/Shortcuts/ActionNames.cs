using System.ComponentModel.DataAnnotations;

namespace VuexyBase.Domain.Enums.Shortcuts
{
    public enum ActionNames
    {
        [Display(Name = "Index")]
        Index = 1,
        
        [Display(Name = "Create")]
        Create = 2,
        
        [Display(Name = "Edit")]
        Edit = 3,
        
        [Display(Name = "Delete")]
        Delete = 4,
        
        [Display(Name = "Details")]
        Details = 5,
        
        [Display(Name = "UpdateSetting")]
        UpdateSetting = 6,
        
        [Display(Name = "UpdateAppInfo")]
        UpdateAppInfo = 7,
        
        [Display(Name = "View")]
        View = 8,
        
        [Display(Name = "List")]
        List = 9,
        
        [Display(Name = "Search")]
        Search = 10,
        
        [Display(Name = "Export")]
        Export = 11,
        
        [Display(Name = "Import")]
        Import = 12,
        
        [Display(Name = "TermsAndUsePolicy")]
        TermsAndUsePolicy = 13
    }
}
