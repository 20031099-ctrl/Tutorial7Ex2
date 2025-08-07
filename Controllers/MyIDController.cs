// File: Controllers/MyIDController.cs
using Microsoft.AspNetCore.Mvc;

namespace Tutorial7Ex2.Controllers
{
    public class MyIDController : Controller
    {
        public IActionResult DescribeMySelf()
        {
            return View();
        }
    }
}