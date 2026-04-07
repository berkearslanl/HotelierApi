using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents
{
    public class SpinnerViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
