using Microsoft.AspNetCore.Mvc;

namespace StoreApp.Components
{
    public class AdminLayoutHeaderVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
