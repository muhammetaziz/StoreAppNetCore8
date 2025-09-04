using Microsoft.AspNetCore.Mvc;

namespace StoreApp.Components
{
    public class AdminLayoutScriptVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
