using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MiddlewareApp.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ExceptionController : ControllerBase
{
    [Route("/error")]
    public IActionResult HandleError() =>
    Problem();
}
