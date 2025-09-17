using Microsoft.AspNetCore.Mvc;
namespace Session1.Controllers
{
    public class HomeController : Controller
    {
        //view : HTML page 
        //Razor Page :html + c# code
   public IActionResult Index()
        {
            return View();
        }
    }
}
