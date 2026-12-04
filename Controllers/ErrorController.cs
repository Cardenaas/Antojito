using Microsoft.AspNetCore.Mvc;

namespace Antojito.Controllers;

public sealed class ErrorController : Controller
{
    [Route("Error")]
    public IActionResult Index() => View();
}
