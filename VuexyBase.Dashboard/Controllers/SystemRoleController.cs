using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemRoles;
using VuexyBase.Application.Application.ViewModels.SystemRoles;
using VuexyBase.Domain.Entities.Authorization;
using VuexyBase.Domain.Enums.Authorization;

namespace VuexyBase.Dashboard.Controllers
{
    public class SystemRoleController : Controller
    {
        private readonly ISystemRoleService _service;

        public SystemRoleController(ISystemRoleService service)
        {
            _service = service;
        }

       
        public async Task<IActionResult> Index()
        {
            var roles = await _service.FilterRole();
            return View(roles);
        }

        public IActionResult Add()
        {
            try
            {
                var model = new AddRoleViewModel();
                // Initialize Modules safely
                try
                {
                    model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error initializing Modules: {ex.Message}");
                    model.Modules = new List<VuexyBase.Domain.Enums.Authorization.Module>();
                }

                // Ensure SelectedPermissions is initialized
                if (model.SelectedPermissions == null)
                {
                    model.SelectedPermissions = new List<string>();
                }
                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Add GET: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                return View(new AddRoleViewModel());
            }
        }


        public async Task<IActionResult> Edit(string id)
        {
            var role = await _service.GetRoleToEdited(id);
            if (role == null)
            {
                return NotFound();


            }
            return View(role);
            //return PartialView("_PartialEdit", role);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditRoleViewModel model)
        {
            try
            {
                // Custom validation for permissions
                if (model.SelectedPermissions == null || !model.SelectedPermissions.Any())
                {
                    ModelState.AddModelError("SelectedPermissions", "يجب اختيار صلاحية واحدة على الأقل");
                }

                if (!ModelState.IsValid)
                {
                    // Reload modules for the view
                    model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                    return View(model);
                }
                
                var (isRoleEdited, errorMessage) = await _service.EditRole(model);

                if (!isRoleEdited)
                {
                    ModelState.AddModelError("", errorMessage);
                    model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                    return View(model);
                }
                
                TempData["SuccessMessage"] = "تم تحديث الصلاحية بنجاح";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "حدث خطأ غير متوقع: " + ex.Message);
                model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                return View(model);
            }
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRole(AddRoleViewModel model)
        {
            try
            {
                // Log entry
                System.Diagnostics.Debug.WriteLine("AddRole POST: Starting");
                
                // Custom validation for permissions
                if (model.SelectedPermissions == null || !model.SelectedPermissions.Any())
                {
                    System.Diagnostics.Debug.WriteLine("AddRole POST: No permissions selected");
                    ModelState.AddModelError("SelectedPermissions", "يجب اختيار صلاحية واحدة على الأقل");
                }

                if (!ModelState.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine("AddRole POST: ModelState invalid, returning view");
                    // Ensure SelectedPermissions is not null
                    if (model.SelectedPermissions == null)
                    {
                        model.SelectedPermissions = new List<string>();
                    }
                    // Initialize Modules for the view
                    try
                    {
                        model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error initializing Modules in POST: {ex.Message}");
                        model.Modules = new List<VuexyBase.Domain.Enums.Authorization.Module>();
                    }
                    return View(model);
                }

                System.Diagnostics.Debug.WriteLine("AddRole POST: Calling service");
                var (isRoleAdded, errorMessage) = await _service.AddRole(model);
                System.Diagnostics.Debug.WriteLine($"AddRole POST: Service returned - Success: {isRoleAdded}, Error: {errorMessage}");
                
                if (!isRoleAdded)
                {
                    System.Diagnostics.Debug.WriteLine("AddRole POST: Role not added, returning view with error");
                    ModelState.AddModelError("", errorMessage);
                    // Ensure SelectedPermissions is not null
                    if (model.SelectedPermissions == null)
                    {
                        model.SelectedPermissions = new List<string>();
                    }
                    // Initialize Modules for the view
                    try
                    {
                        model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error initializing Modules in error handling: {ex.Message}");
                        model.Modules = new List<VuexyBase.Domain.Enums.Authorization.Module>();
                    }
                    return View(model);
                }
                
                System.Diagnostics.Debug.WriteLine("AddRole POST: Success, redirecting to Index");
                TempData["SuccessMessage"] = "تم إضافة الصلاحية بنجاح";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddRole POST: Exception occurred - {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"AddRole POST: Stack trace - {ex.StackTrace}");
                ModelState.AddModelError("", "حدث خطأ غير متوقع: " + ex.Message);
                // Ensure SelectedPermissions is not null
                if (model.SelectedPermissions == null)
                {
                    model.SelectedPermissions = new List<string>();
                }
                // Initialize Modules for the view
                try
                {
                    model.Modules = Enum.GetValues(typeof(VuexyBase.Domain.Enums.Authorization.Module)).Cast<VuexyBase.Domain.Enums.Authorization.Module>().ToList();
                }
                catch (Exception moduleEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error initializing Modules in catch block: {moduleEx.Message}");
                    model.Modules = new List<VuexyBase.Domain.Enums.Authorization.Module>();
                }
                return View(model);
            }
        }


    }
}
