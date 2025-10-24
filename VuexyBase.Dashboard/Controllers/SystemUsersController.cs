using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.SystemUsers;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.User;
using VuexyBase.Application.Application.ViewModels.SystemUsers;
using VuexyBase.Application.Application.ViewModels.User;
using VuexyBase.Domain.Enums.Identities;

namespace VuexyBase.Dashboard.Controllers
{
    public class SystemUsersController : Controller
    {
        private readonly ISystemUserService userService;

        public SystemUsersController(ISystemUserService userService)
        {
            this.userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await userService.FilterUser();
            //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
            ViewBag.Roles = userService.GetAllRoles();
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTablePartial()
        {
            var users = await userService.FilterUser();
            //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
            ViewBag.Roles = userService.GetAllRoles();


            return PartialView("_SystemUserTablePartial", users);
        }

        public IActionResult GetAddTablePartial()
        {
            //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
            ViewBag.Roles = userService.GetAllRoles();


            return PartialView("_PartialAddSystemUser", new AddSystemUserViewModel());

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddSystemUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
                ViewBag.Roles = userService.GetAllRoles();


                return PartialView("_PartialAddSystemUser", model);
            }

            var result = await userService.CreateSystemUser(model);

            if (result == false)
            {
                ModelState.AddModelError("", "An error occurred, re-adding the user");
                //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
                ViewBag.Roles = userService.GetAllRoles();


                return PartialView("_PartialAddSystemUser", model);
            }
            //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
            ViewBag.Roles = userService.GetAllRoles();


            return PartialView("_PartialAddSystemUser");
        }


        public IActionResult GetEditTablePartial()
        {
            ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();

            return PartialView("_PartialEditSystemUser", new UpdateSystemUserViewModel());

        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateSystemUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
                ViewBag.Roles = userService.GetAllRoles();


                return PartialView("_PartialEditSystemUser", model);
            }

            var res = await userService.EditSystemUser(model);

            if (res == false)
            {
                //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
                ViewBag.Roles = userService.GetAllRoles();


                ModelState.AddModelError("", "An error occurred, re-editting the user");
                return PartialView("_PartialEditSystemUser", model);
            }
            //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
            ViewBag.Roles = userService.GetAllRoles();


            return PartialView("_PartialEditSystemUser", new UpdateSystemUserViewModel());
        }


        [HttpPatch]
        public async Task<IActionResult> Delete(string id)
        {
            var IsDeleted = await userService.DeleteSystemUser(id);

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


            //ViewBag.Roles = EnumHelper.ConvertEnumToSelectListItems<Roles>();
            ViewBag.Roles = userService.GetAllRoles();



            return PartialView("_SystemUserTablePartial", user);

        }

        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var summary = await userService.GetSystemUsersStatusNumber();
            return Json(new
            {
                totalCount = summary.TotalCount,
                activeCount = summary.ActiveCount,
                inactiveCount = summary.InactiveCount
            });
        }

        [HttpPost]
        public async Task<IActionResult> GetSystemUsers()
        {
            var draw = int.TryParse(Request.Form["draw"], out var d) ? d : 1;
            var start = int.TryParse(Request.Form["start"], out var s) ? s : 0;
            var length = int.TryParse(Request.Form["length"], out var l) ? l : 10;
            var search = Request.Form["search[value]"].ToString();
            var status = Request.Form["status"].ToString();

            var orderColIndex = int.TryParse(Request.Form["order[0][column]"], out var oc) ? oc : 6;
            var orderDir = Request.Form["order[0][dir]"].ToString();

            string orderColumn = orderColIndex switch
            {
                2 => "name",
                3 => "email",
                4 => "phone",
                5 => "isActive",
                6 => "creationDate",
                _ => "creationDate"
            };

            var (items, total, filtered) = await userService.GetSystemUsersPagedAsync(start, length, search, status, orderColumn, orderDir);

            return Json(new
            {
                pagination = new
                {
                    draw,
                    recordsTotal = total,
                    recordsFiltered = filtered
                },
                result = items.Select(x => new
                {
                    id = x.Id,
                    image = x.Image,
                    name = x.Name,
                    email = x.Email,
                    phone = x.Phone,
                    roleId = x.RoleId ,
                    isActive = x.IsActive,
                    creationDate = x.CreationDate.ToString("yyyy-MM-dd"),
                    roleName = x.RoleName ,
                    
                })
            });
        }
    }
}

