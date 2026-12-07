using DetailingStudio.GCommon;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DetailingStudio.Areas.Administration.Controllers
{
    [Area("Administration")]
    [Authorize(Roles = RoleConstants.Administrator)]
    public abstract class AdminBaseController : Controller
    {
       
    }
}
