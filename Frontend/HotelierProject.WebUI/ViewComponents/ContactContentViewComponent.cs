using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents
{
    public class ContactContentViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
