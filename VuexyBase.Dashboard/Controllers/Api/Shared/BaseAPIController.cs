using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VuexyBase.Application.Common.Helpers;
using VuexyBase.Dashboard.Filters;

namespace VuexyBase.Dashboard.Controllers.Api.Shared
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    [ValidationFilter]
    public class BaseAPIController : ControllerBase
    {
        public string lang => BaseHelper.ApiLang;
        public string userId => BaseHelper.ApiUserId;

    }
}
