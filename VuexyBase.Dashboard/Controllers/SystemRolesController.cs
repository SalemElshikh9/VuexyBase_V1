using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemRoles;

namespace VuexyBase.Dashboard.Controllers
{
    public class SystemRolesController : Controller
    {
        private readonly ISystemRoleService _service;

        public SystemRolesController(ISystemRoleService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _service.FilterRole();
            return View(roles);
        }
    }
}
