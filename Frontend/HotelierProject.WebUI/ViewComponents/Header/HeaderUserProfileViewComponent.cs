using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.Header
{
    public class HeaderUserProfileViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
