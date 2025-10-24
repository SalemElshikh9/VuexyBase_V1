using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Authorization;
using VuexyBase.Application.Persistence;

namespace VuexyBase.Application.Application.Filters
{
    public class HasPermissionAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        private readonly Module _module;
        private readonly ActionType _action;

        public HasPermissionAttribute(Module module, ActionType action)
        {
            _module = module;
            _action = action;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var dbContext = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationDbUser>>();

            var user = await userManager.GetUserAsync(context.HttpContext.User);

            if (user == null)
            {
                context.Result = new ForbidResult();
                return;
            }

            var roles = await userManager.GetRolesAsync(user);

            bool hasPermission = await dbContext.RolePermissions
                .Include(rp => rp.Permission)
                .Include(rp => rp.Role) // make sure Role is included if you use rp.Role.Name
                .AnyAsync(rp =>
                    roles.Contains(rp.Role.Name) &&
                    rp.Permission.Module == _module &&
                    rp.Permission.Action == _action);

            if (!hasPermission)
            {
                context.Result = new ForbidResult();
            }
        }
    }

}



