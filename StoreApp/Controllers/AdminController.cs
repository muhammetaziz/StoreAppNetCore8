using Microsoft.AspNetCore.Mvc;
using StoreApp.Data.Concrete;

namespace StoreApp.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }  
        public IActionResult Contacts()
        {
            return View();
        } 
        public IActionResult Settings()
        {
            return View();
        }

    }
}
