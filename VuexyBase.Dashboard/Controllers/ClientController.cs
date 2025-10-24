using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.User;
using VuexyBase.Application.Application.ViewModels.User;

namespace VuexyBase.Dashboard.Controllers
{
    //[AuthorizeRolesAttribute(Roles.Admin)]
    public class ClientController : Controller
    {
        private readonly IUserService userService;
        private readonly IStringLocalizer Localization;

        public ClientController(IUserService userService, IStringLocalizer localization)
        {
            this.userService = userService;
            Localization = localization;
        }

        public async Task<IActionResult> Index()
        {
            var result = await userService.UserIndex();
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTablePartial()
        {
            var users = await userService.UserIndex();
            return PartialView("_UserTablePartial", users);
        }

        public IActionResult GetAddTablePartial()
        {
            return PartialView("_PartialAddUser", new AddUserViewModel());

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialAddUser", model);
            }

            var result = await userService.CreateUser(model);

            if (result == false)
            {
                ModelState.AddModelError("", "An error occurred, re-adding the user");
                return PartialView("_PartialAddUser", model);
            }
            return PartialView("_PartialAddUser");
        }


        public IActionResult GetEditTablePartial()
        {
            return PartialView("_PartialEditUser", new UpdateUserViewModel());

        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_PartialEditUser", model);
            }

            var res = await userService.EditUser(model);

            if (res == false)
            {
                ModelState.AddModelError("", "An error occurred, re-editting the user");
                return PartialView("_PartialEditUser", model);
            }
            return PartialView("_PartialEditUser", new UpdateUserViewModel());
        }


        [HttpPatch]
        public async Task<IActionResult> Delete(string id)
        {
            var IsDeleted = await userService.DeleteUser(id);

            if (IsDeleted == false)
                return BadRequest(new { success = false, message = "User model not found or delete failed." });

            return Ok(new { success = true });


        }


        [HttpPost]
        public async Task<IActionResult> ChangeState(string id)
        {
            var newState = await userService.ChangeStatus(id);

            if (newState is false)
                return BadRequest(new { success = false, message = "User not found or update failed." });

            //return Json(new { success = true, isActive = newState });
            return Json(new { data = newState });

        }



        [HttpGet]
        public async Task<IActionResult> Filter(int length, string search, string status)
        {
            var user = await userService.FilterUser(length, search, status);

            ViewData["SelectedLength"] = length;
            ViewData["SearchText"] = search;
            ViewData["SelectedStatus"] = status;

            ViewData["FilterActionUrl"] = Url.Action("Filter", "Client");
            ViewData["AddButtonText"] = Localization["AddNewUser"];
            ViewData["AddButtonTarget"] = "#offcanvasAddData";
            ViewData["ShowStatusFilter"] = true;
            ViewData["ShowAddButton"] = true;

            return PartialView("_UserTablePartial", user);

        }
    }
}
