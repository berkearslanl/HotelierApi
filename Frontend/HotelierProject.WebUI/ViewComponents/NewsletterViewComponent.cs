using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents
{
    public class NewsletterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
