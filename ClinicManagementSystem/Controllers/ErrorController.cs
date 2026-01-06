using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    [Route("Error")]
    public class ErrorController : Controller
    {
        // Handle status codes: /Error/StatusCode/404
        [Route("StatusCode/{code}")]
        public IActionResult StatusCodeHandler(int code)
        {
            Response.StatusCode = code;

            if (code == 404)
            {
                // reuse Views/Shared/NotFound.cshtml
                return View("NotFound");
            }

            // fallback generic error view; create Views/Shared/Error.cshtml below
            return View("Error");
        }

        // Optional direct NotFound action
        [Route("NotFound")]
        public IActionResult NotFoundPage()
        {
            Response.StatusCode = 404;
            return View("NotFound");
        }
    }
}
