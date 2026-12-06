using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DetailingStudio.Controllers
{
    [AllowAnonymous]

    public class ErrorController : Controller
    {
        [Route("Error/{statusCode:int}")]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult HandleError(int statusCode)
        {
            Response.StatusCode = statusCode;

            return statusCode switch
            {
                404 => View("NotFound"),
                500 => View("ServerError"),
                _ => View("GeneralError", statusCode)
            };
        }
    }
}
