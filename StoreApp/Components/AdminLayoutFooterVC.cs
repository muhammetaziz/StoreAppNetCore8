using Microsoft.AspNetCore.Mvc;

namespace StoreApp.Components
{
    public class AdminLayoutFooterVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
