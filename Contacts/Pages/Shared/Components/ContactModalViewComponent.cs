using Contacts.Models;
using Microsoft.AspNetCore.Mvc;

namespace Contacts.Pages.Shared.Components
{
    public class ContactModalViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("ContactModal");
        }
    }
}
