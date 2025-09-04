using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace StoreApp.Components
{
    public class AdminLayoutNavbarVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        } 
    }
}
