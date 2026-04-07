using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
