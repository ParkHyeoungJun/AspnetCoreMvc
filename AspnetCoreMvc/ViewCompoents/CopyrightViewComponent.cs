using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvc.ViewCompoents
{
    public class CopyrightViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
           return View();
        }
    }
}
