using Microsoft.AspNetCore.Mvc;

namespace StoreApp.Components
{
    public class AdminLayoutSidebarVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
