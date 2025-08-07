using Microsoft.AspNetCore.Mvc;

namespace Tutorial7Ex2.Controllers
{
    public class StudentController : Controller
    {
        // Existing Index action here...

        public IActionResult Welcome(string name, int numTimes = 1)
        {
            ViewData["Message"] = "Hello " + name;
            ViewData["NumTimes"] = numTimes;
            return View();
        }
    }
}