using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents
{
    public class VideoViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
