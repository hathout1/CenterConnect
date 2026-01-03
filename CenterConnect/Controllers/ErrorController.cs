using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CenterConnect.Controllers
{
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(ILogger<ErrorController> logger)
        {
            _logger = logger;
        }

        [Route("Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error,
                    "Error occurred at path: {Path}",
                    exceptionFeature.Path);
            }

            return View();
        }

        [Route("Error/{statusCode}")]
        public IActionResult HandleErrorCode(int statusCode)
        {
            var statusCodeData = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            _logger.LogWarning("Status code {StatusCode} occurred. Original path: {Path}",
                statusCode,
                statusCodeData?.OriginalPath);

            ViewBag.StatusCode = statusCode;
            ViewBag.OriginalPath = statusCodeData?.OriginalPath;

            return statusCode switch
            {
                404 => View("404"),
                403 => View("403"),
                500 => View("500"),
                _ => View("Error")
            };
        }
    }
}