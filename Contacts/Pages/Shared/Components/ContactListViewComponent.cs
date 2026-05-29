using Contacts.Models;
using Microsoft.AspNetCore.Mvc;

namespace Contacts.Pages.Shared.Components
{
    public class ContactListViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IEnumerable<Contact> contacts)
        {
            return View("ContactList",contacts);
        }
    }
}
