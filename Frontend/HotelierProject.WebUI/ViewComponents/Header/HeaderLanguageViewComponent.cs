using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.Header
{
    public class HeaderLanguageViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
